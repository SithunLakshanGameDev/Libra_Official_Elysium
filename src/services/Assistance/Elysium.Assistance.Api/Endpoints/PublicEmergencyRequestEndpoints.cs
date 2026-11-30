using System.Security.Cryptography;
using System.Text;
using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Contracts.IntegrationEvents;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.Crises;
using Elysium.Assistance.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Assistance.Api.Endpoints;

public static class PublicEmergencyRequestEndpoints
{
    private const string RateLimitPolicyName = "public-emergency";

    public static IEndpointRouteBuilder MapPublicEmergencyRequestEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/v1/public/emergency-requests")
            .WithTags("Public Emergency Requests");

        group.MapPost("/", SubmitAsync)
            .WithName("SubmitPublicEmergencyRequest")
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicyName)
            .Produces<PublicEmergencyRequestCreatedResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapGet("/{reference}", GetStatusAsync)
            .WithName("GetPublicEmergencyRequestStatus")
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicyName)
            .Produces<PublicEmergencyRequestStatusResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static async Task<IResult> SubmitAsync(
        [FromBody] SubmitPublicEmergencyRequestDto request,
        AssistanceDbContext dbContext,
        IAssistanceRequestRepository repository,
        IIntegrationEventSerializer eventSerializer,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Honeypot))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Request rejected.",
                detail: "The submission could not be accepted.");
        }

        var validationError = ValidateSubmitRequest(request);
        if (validationError is not null)
        {
            return Results.ValidationProblem(
                validationError,
                title: "One or more validation errors occurred.");
        }

        var crisisId = request.CrisisId;
        if (!crisisId.HasValue || crisisId.Value == Guid.Empty)
        {
            crisisId = await ResolveDefaultCrisisIdAsync(
                dbContext,
                cancellationToken);

            if (!crisisId.HasValue)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Emergency intake unavailable.",
                    detail:
                        "No active crisis is configured for guest submissions.");
            }
        }
        else if (!await repository.CrisisExistsAsync(
                     crisisId.Value,
                     cancellationToken))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid crisis.",
                detail: "The specified crisis does not exist.");
        }

        if (request.OperationalAreaId.HasValue)
        {
            var belongs = await repository.OperationalAreaBelongsToCrisisAsync(
                request.OperationalAreaId.Value,
                crisisId.Value,
                cancellationToken);

            if (!belongs)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid operational area.",
                    detail:
                        "The operational area does not belong to the specified crisis.");
            }
        }

        var referenceNumber =
            await GenerateUniqueEmergencyReferenceAsync(
                repository,
                cancellationToken);

        var trackingCode = GenerateTrackingCode();
        var trackingCodeHash = HashTrackingCode(trackingCode);

        var assistanceRequest = AssistanceRequest.SubmitAsGuest(
            crisisId.Value,
            referenceNumber,
            request.RequestType.Trim(),
            request.Description.Trim(),
            request.PeopleAffected,
            request.GuestContactName.Trim(),
            request.GuestContactPhone.Trim(),
            request.GuestContactEmail,
            trackingCodeHash,
            request.Urgency.Trim(),
            request.OperationalAreaId);

        var initialHistory = new AssistanceRequestStatusHistory(
            assistanceRequest.Id,
            AssistanceRequestStatus.Submitted,
            AssistanceRequestStatus.Submitted,
            AssistanceRequest.GuestSubmissionActorId,
            "Guest emergency request submitted.");

        repository.AddRequest(assistanceRequest);
        repository.AddStatusHistory(initialHistory);

        var payload = new AssistanceRequestSubmitted(
            assistanceRequest.Id,
            assistanceRequest.ReferenceNumber,
            assistanceRequest.CrisisId,
            assistanceRequest.OperationalAreaId,
            assistanceRequest.RequestType,
            assistanceRequest.PeopleAffected,
            Guid.Empty,
            assistanceRequest.SubmittedAtUtc);

        var correlationId = Guid.NewGuid();
        var envelope = new IntegrationEventEnvelope<AssistanceRequestSubmitted>(
            MessageId: Guid.NewGuid(),
            EventType: IntegrationEventNames.AssistanceRequestSubmitted,
            EventVersion: 1,
            OccurredAtUtc: assistanceRequest.SubmittedAtUtc,
            CorrelationId: correlationId,
            CausationId: correlationId,
            Producer: IntegrationEventProducers.AssistanceService,
            Payload: payload);

        repository.AddOutboxMessage(
            eventSerializer.CreateOutboxMessage(envelope));

        await repository.SaveChangesAsync(cancellationToken);

        return Results.Created(
            $"/api/v1/public/emergency-requests/{referenceNumber}",
            new PublicEmergencyRequestCreatedResponse(
                referenceNumber,
                trackingCode,
                assistanceRequest.Status.ToString(),
                assistanceRequest.SubmittedAtUtc));
    }

    private static async Task<IResult> GetStatusAsync(
        string reference,
        [FromQuery] string? code,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(reference)
            || string.IsNullOrWhiteSpace(code))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Request was not found.");
        }

        var request = await dbContext.AssistanceRequests
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item =>
                    item.ReferenceNumber == reference.Trim()
                    && item.TrackingCodeHash != null,
                cancellationToken);

        if (request is null
            || request.TrackingCodeHash is null
            || !VerifyTrackingCode(code, request.TrackingCodeHash))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Request was not found.");
        }

        return Results.Ok(
            new PublicEmergencyRequestStatusResponse(
                request.ReferenceNumber,
                request.Status.ToString(),
                request.SubmittedAtUtc,
                request.UpdatedAtUtc,
                request.ClosedAtUtc));
    }

    private static async Task<Guid?> ResolveDefaultCrisisIdAsync(
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var activeCrisisId = await dbContext.Crises
            .AsNoTracking()
            .Where(crisis => crisis.Status == CrisisStatus.Active)
            .OrderBy(crisis => crisis.StartedAtUtc)
            .Select(crisis => crisis.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (activeCrisisId != Guid.Empty)
        {
            return activeCrisisId;
        }

        var anyCrisisId = await dbContext.Crises
            .AsNoTracking()
            .OrderByDescending(crisis => crisis.StartedAtUtc)
            .Select(crisis => crisis.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return anyCrisisId == Guid.Empty ? null : anyCrisisId;
    }

    private static async Task<string> GenerateUniqueEmergencyReferenceAsync(
        IAssistanceRequestRepository repository,
        CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var suffix = RandomNumberGenerator
                .GetHexString(4)
                .ToUpperInvariant();

            var referenceNumber =
                $"ER-{DateTime.UtcNow:yyyyMMdd}-{suffix}";

            if (!await repository.ReferenceNumberExistsAsync(
                    referenceNumber,
                    cancellationToken))
            {
                return referenceNumber;
            }
        }

        throw new InvalidOperationException(
            "A unique emergency reference number could not be generated.");
    }

    private static string GenerateTrackingCode()
    {
        var bytes = RandomNumberGenerator.GetBytes(16);
        return Base64UrlEncode(bytes);
    }

    private static string HashTrackingCode(string trackingCode)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(trackingCode));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static bool VerifyTrackingCode(
        string providedCode,
        string storedHashHex)
    {
        var computedHash = HashTrackingCode(providedCode);
        var providedBytes = Encoding.UTF8.GetBytes(computedHash);
        var storedBytes = Encoding.UTF8.GetBytes(
            storedHashHex.Trim().ToLowerInvariant());

        return providedBytes.Length == storedBytes.Length
            && CryptographicOperations.FixedTimeEquals(
                providedBytes,
                storedBytes);
    }

    private static string Base64UrlEncode(byte[] data)
    {
        return Convert.ToBase64String(data)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static Dictionary<string, string[]>? ValidateSubmitRequest(
        SubmitPublicEmergencyRequestDto request)
    {
        var errors = new Dictionary<string, List<string>>();

        if (string.IsNullOrWhiteSpace(request.RequestType))
        {
            errors.Add(nameof(request.RequestType), ["Request type is required."]);
        }

        if (string.IsNullOrWhiteSpace(request.Description)
            || request.Description.Length < 20
            || request.Description.Length > 2000)
        {
            errors.Add(
                nameof(request.Description),
                ["Description must be between 20 and 2000 characters."]);
        }

        if (request.PeopleAffected <= 0)
        {
            errors.Add(
                nameof(request.PeopleAffected),
                ["People affected must be greater than zero."]);
        }

        if (string.IsNullOrWhiteSpace(request.Urgency)
            || (!string.Equals(request.Urgency, "High", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(request.Urgency, "Critical", StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add(
                nameof(request.Urgency),
                ["Urgency must be High or Critical."]);
        }

        if (string.IsNullOrWhiteSpace(request.GuestContactName))
        {
            errors.Add(
                nameof(request.GuestContactName),
                ["Guest contact name is required."]);
        }

        if (string.IsNullOrWhiteSpace(request.GuestContactPhone))
        {
            errors.Add(
                nameof(request.GuestContactPhone),
                ["Guest contact phone is required."]);
        }

        return errors.Count == 0
            ? null
            : errors.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.ToArray());
    }
}

public sealed record SubmitPublicEmergencyRequestDto(
    string RequestType,
    string Description,
    int PeopleAffected,
    string Urgency,
    string GuestContactName,
    string GuestContactPhone,
    string? GuestContactEmail,
    Guid? CrisisId,
    string? Honeypot,
    Guid? OperationalAreaId);

public sealed record PublicEmergencyRequestCreatedResponse(
    string ReferenceNumber,
    string TrackingCode,
    string Status,
    DateTime SubmittedAtUtc);

public sealed record PublicEmergencyRequestStatusResponse(
    string ReferenceNumber,
    string Status,
    DateTime SubmittedAtUtc,
    DateTime UpdatedAtUtc,
    DateTime? ClosedAtUtc);