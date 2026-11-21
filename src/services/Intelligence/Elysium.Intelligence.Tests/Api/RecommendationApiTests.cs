using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Elysium.Intelligence.Api.Recommendations;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Intelligence.Tests.Api;

public sealed class RecommendationApiTests : IClassFixture<IntelligenceApiFactory>
{
    private const string CriticalExplanation =
        "Priority Critical. Material factors: urgency 100 (weight 0.70), people affected 500 (weight 0.30). Score 1.0000. Confidence 0.9000.";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly IntelligenceApiFactory _factory;
    private readonly HttpClient _client;

    public RecommendationApiTests(IntelligenceApiFactory factory)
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
    public async Task Post_CriticalVector_StoresProviderMetadata()
    {
        var subjectId = Guid.NewGuid();
        var actorId = Guid.NewGuid();

        var response = await PostPriorityAsync(subjectId, actorId, urgency: 100, peopleAffected: 500);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RecommendationResponse>(Json);
        Assert.NotNull(body);
        Assert.Equal(PriorityLevel.Critical, body.Priority);
        Assert.Equal(1.0000m, body.Score);
        Assert.Equal(0.9000m, body.Confidence);
        Assert.Equal(CriticalExplanation, body.Explanation);
        Assert.Equal("rule-based", body.ProviderName);
        Assert.Equal("2", body.ProviderVersion);
        Assert.Equal(RecommendationStatus.AwaitingReview, body.Status);
        Assert.True(body.RequiresHumanReview);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IntelligenceDbContext>();
        var stored = await db.Recommendations.SingleAsync(x => x.Id == body.Id);
        Assert.Equal("rule-based", stored.ProviderName);
        Assert.Equal("2", stored.ProviderVersion);
        Assert.Equal(PriorityLevel.Critical, stored.Priority);
        Assert.Equal(1.0000m, stored.Score);
        var audit = await db.AuditRecords.SingleAsync(x => x.SubjectId == subjectId && x.ActorId == actorId);
        Assert.Contains("version=2", audit.PayloadSummary, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_WithTheSameInputs_ReturnsTheSameAdviceAndANewId()
    {
        var subjectId = Guid.NewGuid();
        var actorId = Guid.NewGuid();

        var firstResponse = await PostPriorityAsync(subjectId, actorId, urgency: 100, peopleAffected: 500);
        var secondResponse = await PostPriorityAsync(subjectId, actorId, urgency: 100, peopleAffected: 500);
        var first = await firstResponse.Content.ReadFromJsonAsync<RecommendationResponse>(Json);
        var second = await secondResponse.Content.ReadFromJsonAsync<RecommendationResponse>(Json);

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(first.Priority, second.Priority);
        Assert.Equal(first.Score, second.Score);
        Assert.Equal(first.Confidence, second.Confidence);
        Assert.Equal(first.Explanation, second.Explanation);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task Post_WhenUrgencyIsOmitted_ReturnsLowerConfidence()
    {
        var response = await PostPriorityAsync(
            Guid.NewGuid(),
            Guid.NewGuid(),
            urgency: null,
            peopleAffected: 500);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RecommendationResponse>(Json);
        Assert.NotNull(body);
        Assert.Equal(PriorityLevel.Critical, body.Priority);
        Assert.Equal(1.0000m, body.Score);
        Assert.Equal(0.5500m, body.Confidence);
        Assert.Contains("Omitted factors: urgency", body.Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_WhenUrgencyIsOutsideRange_ReturnsProblemDetails()
    {
        const string correlationId = "3ae75f85-270f-4a02-a8b5-6e89658f74ef";
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/recommendations")
        {
            Content = JsonContent.Create(new
            {
                subjectId = Guid.NewGuid(),
                subjectType = "AssistanceRequest",
                kind = "Priority",
                urgency = 101,
                peopleAffected = 10,
                actorId = Guid.NewGuid()
            }, options: Json)
        };
        request.Headers.Add("X-Correlation-Id", correlationId);

        var response = await _client.SendAsync(request);
        var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(correlationId, response.Headers.GetValues("X-Correlation-Id").Single());
        Assert.Equal(correlationId, document.RootElement.GetProperty("correlationId").GetString());
        Assert.Equal(400, document.RootElement.GetProperty("status").GetInt32());
        Assert.Contains(
            "Urgency must be between 0 and 100.",
            document.RootElement.GetProperty("errors").GetProperty("urgency")[0].GetString(),
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_ReturnsTheStoredRecommendation()
    {
        var created = await PostPriorityAsync(Guid.NewGuid(), Guid.NewGuid(), urgency: 100, peopleAffected: 500);
        var posted = await created.Content.ReadFromJsonAsync<RecommendationResponse>(Json);
        Assert.NotNull(posted);

        var response = await _client.GetAsync($"/api/v1/recommendations/{posted.Id}");
        var body = await response.Content.ReadFromJsonAsync<RecommendationResponse>(Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(body);
        Assert.Equal(posted.Id, body.Id);
        Assert.Equal("rule-based", body.ProviderName);
        Assert.Equal("2", body.ProviderVersion);
        Assert.Equal(CriticalExplanation, body.Explanation);
        Assert.NotNull(created.Headers.Location);
        Assert.EndsWith(
            $"/api/v1/recommendations/{posted.Id}",
            created.Headers.Location.OriginalString,
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_WhenTheRecommendationDoesNotExist_ReturnsProblemDetails()
    {
        const string correlationId = "11111111-2222-3333-4444-555555555555";
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/api/v1/recommendations/{Guid.NewGuid()}");
        request.Headers.Add("X-Correlation-Id", correlationId);

        var response = await _client.SendAsync(request);
        var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(correlationId, document.RootElement.GetProperty("correlationId").GetString());
        Assert.Equal(404, document.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("Recommendation was not found.", document.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Post_WhenBothPriorityFactorsAreOmitted_ReturnsLowConfidence()
    {
        var response = await PostPriorityAsync(Guid.NewGuid(), Guid.NewGuid(), urgency: null, peopleAffected: null);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RecommendationResponse>(Json);
        Assert.NotNull(body);
        Assert.Equal(PriorityLevel.Low, body.Priority);
        Assert.Equal(0.0000m, body.Score);
        Assert.Equal(0.2500m, body.Confidence);
        Assert.Contains("Omitted factors: urgency, people affected.", body.Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_ForAllocation_StoresAdviceWithoutAPriorityBand()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/recommendations",
            new
            {
                subjectId = Guid.NewGuid(),
                subjectType = "Allocation",
                kind = "Allocation",
                urgency = 10,
                peopleAffected = 10,
                coverageRatio = 1,
                actorId = Guid.NewGuid()
            },
            Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RecommendationResponse>(Json);
        Assert.NotNull(body);
        Assert.Null(body.Priority);
        Assert.Null(body.Score);
        Assert.Equal(0.9000m, body.Confidence);
        Assert.Equal("rule-based", body.ProviderName);
        Assert.Equal("2", body.ProviderVersion);
        Assert.Equal(
            "Allocation recommendation based on coverage ratio 1. Confidence 0.9000.",
            body.Explanation);
        Assert.Equal(RecommendationStatus.AwaitingReview, body.Status);
    }

    [Fact]
    public async Task Post_WhenActorIsMissing_ReturnsProblemDetails()
    {
        var response = await PostPriorityAsync(Guid.NewGuid(), Guid.Empty, urgency: 10, peopleAffected: 1);
        var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(
            "Actor ID is required.",
            document.RootElement.GetProperty("errors").GetProperty("actorId")[0].GetString(),
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_WhenPeopleAffectedIsNegative_ReturnsProblemDetails()
    {
        var response = await PostPriorityAsync(Guid.NewGuid(), Guid.NewGuid(), urgency: 10, peopleAffected: -1);
        var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(
            "People affected cannot be negative.",
            document.RootElement.GetProperty("errors").GetProperty("peopleAffected")[0].GetString(),
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_WhenSubjectTypeExceedsTheColumn_ReturnsProblemDetails()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/recommendations",
            new
            {
                subjectId = Guid.NewGuid(),
                subjectType = new string('A', Recommendation.MaxSubjectTypeLength + 1),
                kind = "Priority",
                urgency = 10,
                peopleAffected = 1,
                actorId = Guid.NewGuid()
            },
            Json);
        var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(
            "Subject type must be",
            document.RootElement.GetProperty("errors").GetProperty("subjectType")[0].GetString(),
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_WhenKindIsUnknown_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/recommendations",
            new
            {
                subjectId = Guid.NewGuid(),
                subjectType = "AssistanceRequest",
                kind = "Nope",
                urgency = 10,
                peopleAffected = 1,
                actorId = Guid.NewGuid()
            },
            Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Health_RemainsAvailable()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public void Endpoints_ExposeHealthAndRecommendationRoutes()
    {
        var routes = _factory.Services
            .GetRequiredService<EndpointDataSource>()
            .Endpoints
            .OfType<RouteEndpoint>()
            .Select(endpoint => endpoint.RoutePattern.RawText)
            .ToList();

        Assert.Contains("/health", routes);
        Assert.Contains(routes, route => route is "/api/v1/recommendations" or "/api/v1/recommendations/");
        Assert.Contains("/api/v1/recommendations/{id:guid}", routes);
    }

    private Task<HttpResponseMessage> PostPriorityAsync(
        Guid subjectId,
        Guid actorId,
        int? urgency,
        int? peopleAffected)
    {
        return _client.PostAsJsonAsync(
            "/api/v1/recommendations",
            new
            {
                subjectId,
                subjectType = "AssistanceRequest",
                kind = "Priority",
                urgency,
                peopleAffected,
                actorId
            },
            Json);
    }
}
