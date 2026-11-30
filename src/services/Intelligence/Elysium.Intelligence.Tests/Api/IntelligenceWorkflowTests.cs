using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Elysium.Intelligence.Api;
using Elysium.Intelligence.Application.Mapping;
using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Notifications;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;
using Elysium.Intelligence.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Intelligence.Tests.Api;

public sealed class IntelligenceWorkflowTests : IClassFixture<IntelligenceApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly IntelligenceApiFactory _factory;
    private readonly HttpClient _client;

    public IntelligenceWorkflowTests(IntelligenceApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IntelligenceDbContext>();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task Review_RecordsOriginalAndFinalDecision_AndBlocksASecondReview()
    {
        var created = await CreatePriorityAsync();
        var reviewerId = Guid.NewGuid();

        var review = await _client.SendAsync(Request(
            HttpMethod.Post,
            $"/api/v1/recommendations/{created.Id}/reviews",
            new ReviewRecommendationRequest(reviewerId, ReviewDecision.Rejected, true, "Coverage is already assigned."),
            role: "Reviewer"));

        Assert.Equal(HttpStatusCode.OK, review.StatusCode);
        var body = await review.Content.ReadFromJsonAsync<ReviewRecommendationResponse>(Json);
        Assert.NotNull(body);
        Assert.Equal(RecommendationStatus.AwaitingReview, body.OriginalStatus);
        Assert.Equal(RecommendationStatus.Rejected, body.FinalStatus);
        Assert.Equal(reviewerId, body.ReviewerUserId);
        Assert.Equal("Coverage is already assigned.", body.OverrideReason);

        var again = await _client.SendAsync(Request(
            HttpMethod.Post,
            $"/api/v1/recommendations/{created.Id}/reviews",
            new ReviewRecommendationRequest(reviewerId, ReviewDecision.Approved, true, null),
            role: "Reviewer"));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task Review_ForModified_IsRejectedOnTheHttpEndpoint()
    {
        var created = await CreatePriorityAsync();
        var review = await _client.SendAsync(Request(
            HttpMethod.Post,
            $"/api/v1/recommendations/{created.Id}/reviews",
            new ReviewRecommendationRequest(Guid.NewGuid(), ReviewDecision.Modified, true, "Changed after the event."),
            role: "Reviewer"));

        Assert.Equal((HttpStatusCode)422, review.StatusCode);
    }

    [Fact]
    public async Task Review_WithoutRole_IsUnauthorized_AndDoesNotChangeTheRecommendation()
    {
        var created = await CreatePriorityAsync();
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/recommendations/{created.Id}/reviews",
            new ReviewRecommendationRequest(Guid.NewGuid(), ReviewDecision.Approved, true, null));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IntelligenceDbContext>();
        var stored = await db.Recommendations.SingleAsync(x => x.Id == created.Id);
        Assert.Equal(RecommendationStatus.AwaitingReview, stored.Status);
    }

    [Fact]
    public async Task Review_ModifiedDecision_IsUnprocessable()
    {
        var created = await CreatePriorityAsync();
        var response = await _client.SendAsync(Request(
            HttpMethod.Post,
            $"/api/v1/recommendations/{created.Id}/reviews",
            new ReviewRecommendationRequest(Guid.NewGuid(), ReviewDecision.Modified, true, "Use event workflow."),
            role: "Reviewer"));

        Assert.Equal((HttpStatusCode)422, response.StatusCode);
    }

    [Fact]
    public async Task AuditQuery_RequiresAnAuditor_AndReturnsBothRecords()
    {
        var created = await CreatePriorityAsync();
        await _client.SendAsync(Request(
            HttpMethod.Post,
            $"/api/v1/recommendations/{created.Id}/reviews",
            new ReviewRecommendationRequest(Guid.NewGuid(), ReviewDecision.Approved, true, "Confirmed"),
            role: "Coordinator"));

        var denied = await _client.GetAsync($"/api/v1/audit-records?subjectType=AssistanceRequest&subjectId={created.SubjectId}");
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/api/v1/audit-records?subjectType=AssistanceRequest&subjectId={created.SubjectId}");
        request.Headers.Add("X-Actor-Role", "Auditor");
        var allowed = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        var records = await allowed.Content.ReadFromJsonAsync<AuditRecordResponse[]>(Json);
        Assert.NotNull(records);
        Assert.Contains(records, x => x.Action == "recommendation.recorded");
        Assert.Contains(records, x => x.Action == "recommendation.reviewed" && x.PayloadSummary.Contains("finalStatus=Accepted", StringComparison.Ordinal));
        Assert.All(records, x => Assert.DoesNotContain("Password", x.PayloadSummary, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task AuditAndReviews_CannotBeChangedAfterTheyAreStored()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IntelligenceDbContext>();
        var audit = new AuditRecord(Guid.NewGuid(), "recommendation.recorded", "AssistanceRequest", Guid.NewGuid(), "priority=High");
        db.AuditRecords.Add(audit);
        await db.SaveChangesAsync();

        db.Entry(audit).Property(nameof(AuditRecord.Action)).CurrentValue = "tampered";
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Email_SendsOnce_RetriesATransientFailure_AndStopsAPermanentFailure()
    {
        var subjectId = Guid.NewGuid();
        var key = "email-" + Guid.NewGuid().ToString("N");

        var first = await SendEmailAsync(key, "coordinator@example.com", subjectId);
        var firstBody = await first.Content.ReadFromJsonAsync<SendEmailResponse>(Json);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.NotNull(firstBody);
        Assert.False(firstBody.Duplicate);
        Assert.Equal(NotificationDeliveryStatus.Sent, firstBody.Status);
        Assert.Equal(1, firstBody.AttemptCount);

        var second = await SendEmailAsync(key, "coordinator@example.com", subjectId);
        var secondBody = await second.Content.ReadFromJsonAsync<SendEmailResponse>(Json);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.NotNull(secondBody);
        Assert.True(secondBody.Duplicate);
        Assert.Equal(firstBody.AttemptId, secondBody.AttemptId);
        Assert.Equal(1, secondBody.AttemptCount);

        var conflict = await SendEmailAsync(key, "other@example.com", subjectId);
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);

        var flaky = await SendEmailAsync("flaky-" + Guid.NewGuid().ToString("N"), "flaky@example.com", subjectId);
        var flakyBody = await flaky.Content.ReadFromJsonAsync<SendEmailResponse>(Json);
        Assert.NotNull(flakyBody);
        Assert.Equal(NotificationDeliveryStatus.Sent, flakyBody.Status);
        Assert.Equal(2, flakyBody.AttemptCount);

        var transient = await SendEmailAsync("transient-" + Guid.NewGuid().ToString("N"), "transient@example.com", subjectId);
        var transientBody = await transient.Content.ReadFromJsonAsync<SendEmailResponse>(Json);
        Assert.NotNull(transientBody);
        Assert.Equal(NotificationDeliveryStatus.Failed, transientBody.Status);
        Assert.True(transientBody.IsTerminal);
        Assert.Equal(3, transientBody.AttemptCount);

        var permanent = await SendEmailAsync("permanent-" + Guid.NewGuid().ToString("N"), "permanent@example.com", subjectId);
        var permanentBody = await permanent.Content.ReadFromJsonAsync<SendEmailResponse>(Json);
        Assert.NotNull(permanentBody);
        Assert.Equal(NotificationDeliveryStatus.Failed, permanentBody.Status);
        Assert.True(permanentBody.IsTerminal);
        Assert.Equal(1, permanentBody.AttemptCount);
    }

    [Fact]
    public async Task Email_WithoutRole_IsUnauthorized()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/notifications/email",
            new SendEmailRequest(
                "key-" + Guid.NewGuid().ToString("N"),
                "coordinator@example.com",
                "recommendation-recorded",
                "AssistanceRequest",
                Guid.NewGuid(),
                new Dictionary<string, string>
                {
                    ["priority"] = "High",
                    ["subjectType"] = "AssistanceRequest"
                }),
            Json);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Mapping_AcceptsAValidLocation_RejectsBadCoordinates_AndFallsBackWhenTheProviderFails()
    {
        var success = await _client.PostAsJsonAsync(
            "/api/v1/locations/lookup",
            new LocationLookupRequest(6.9270794m, 79.8612431m, null, null));
        Assert.Equal(HttpStatusCode.OK, success.StatusCode);
        var located = await success.Content.ReadFromJsonAsync<LocationLookupResponse>(Json);
        Assert.NotNull(located);
        Assert.Equal("provider", located.Source);
        Assert.Equal(6.927079m, located.Latitude);
        Assert.DoesNotContain("key", located.Source, StringComparison.OrdinalIgnoreCase);

        var invalid = await _client.PostAsJsonAsync(
            "/api/v1/locations/lookup",
            new LocationLookupRequest(91m, 0m, 6m, 79m));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var decision = await new FallbackMappingService(new BrokenMappingProvider(), TimeSpan.FromMilliseconds(200))
            .LookupAsync(6.9m, 79.8m, 7.1m, 80.2m, CancellationToken.None);
        Assert.Equal("stored", decision.Source);
        Assert.Equal(7.1m, decision.Latitude);
        Assert.Equal(80.2m, decision.Longitude);

        await Assert.ThrowsAsync<MappingUnavailableException>(() =>
            new FallbackMappingService(new BrokenMappingProvider(), TimeSpan.FromMilliseconds(200))
                .LookupAsync(6.9m, 79.8m, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task Mapping_UsesTheCachedProviderResult_AndTimesOutToStoredCoordinates()
    {
        var provider = new CountingMappingProvider();
        var service = new FallbackMappingService(provider, TimeSpan.FromSeconds(2), TimeSpan.FromMinutes(5));

        var first = await service.LookupAsync(6.5m, 79.5m, null, null, CancellationToken.None);
        var second = await service.LookupAsync(6.5m, 79.5m, null, null, CancellationToken.None);

        Assert.Equal("provider", first.Source);
        Assert.Equal("provider", second.Source);
        Assert.Equal(1, provider.Calls);

        var timedOut = await new FallbackMappingService(new SlowMappingProvider(), TimeSpan.FromMilliseconds(50))
            .LookupAsync(6.5m, 79.5m, 1.25m, 2.5m, CancellationToken.None);
        Assert.Equal("stored", timedOut.Source);
        Assert.Equal(1.25m, timedOut.Latitude);
    }

    private async Task<CreatedRecommendation> CreatePriorityAsync()
    {
        var subjectId = Guid.NewGuid();
        var response = await _client.PostAsJsonAsync("/api/v1/recommendations", new
        {
            subjectId,
            subjectType = "AssistanceRequest",
            kind = "Priority",
            urgency = 80,
            peopleAffected = 100,
            coverageRatio = 0.4m,
            actorId = Guid.NewGuid()
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<CreatedRecommendation>(Json);
        Assert.NotNull(body);
        return body with { SubjectId = subjectId };
    }

    private Task<HttpResponseMessage> SendEmailAsync(string key, string recipient, Guid subjectId)
    {
        return _client.SendAsync(Request(
            HttpMethod.Post,
            "/api/v1/notifications/email",
            new SendEmailRequest(key, recipient, "recommendation-recorded", "AssistanceRequest", subjectId, new Dictionary<string, string>
            {
                ["priority"] = "High",
                ["subjectType"] = "AssistanceRequest"
            }),
            role: "Coordinator",
            actorId: Guid.NewGuid()));
    }

    private static HttpRequestMessage Request(HttpMethod method, string url, object body, string? role = null, Guid? actorId = null)
    {
        var request = new HttpRequestMessage(method, url)
        {
            Content = JsonContent.Create(body, options: Json)
        };
        if (role is not null)
        {
            request.Headers.Add("X-Actor-Role", role);
        }

        if (actorId is Guid id)
        {
            request.Headers.Add("X-Actor-Id", id.ToString());
        }

        return request;
    }

    private sealed record CreatedRecommendation(Guid Id, Guid SubjectId);

    private sealed class BrokenMappingProvider : IMappingProvider
    {
        public string ProviderName => "broken";

        public MappingLookupResult Lookup(decimal? latitude, decimal? longitude)
        {
            throw new InvalidOperationException("The mapping provider is down.");
        }
    }

    private sealed class CountingMappingProvider : IMappingProvider
    {
        public int Calls { get; private set; }

        public string ProviderName => "counting";

        public MappingLookupResult Lookup(decimal? latitude, decimal? longitude)
        {
            Calls++;
            return MappingLookupResult.LocatedAt(ProviderName, latitude!.Value, longitude!.Value);
        }
    }

    private sealed class SlowMappingProvider : IMappingProvider
    {
        public string ProviderName => "slow";

        public MappingLookupResult Lookup(decimal? latitude, decimal? longitude)
        {
            throw new NotSupportedException();
        }

        public async Task<MappingLookupResult> LookupAsync(
            decimal? latitude,
            decimal? longitude,
            CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            throw new InvalidOperationException("The provider should have timed out.");
        }
    }
}
