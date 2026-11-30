using System.Globalization;
using System.Text.Json;
using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Contracts.IntegrationEvents;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Integration;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Application.Integration;

public sealed class IntegrationEventDispatcher
{
    private readonly IIntegrationEventStore _store;
    private readonly IAiRecommendationProvider _recommendations;
    private readonly EmailDeliveryService _emails;
    private readonly WorkflowNotificationOptions _notifications;
    private readonly IUserNotificationService _inAppNotifications;

    public IntegrationEventDispatcher(
        IIntegrationEventStore store,
        IAiRecommendationProvider recommendations,
        EmailDeliveryService emails,
        WorkflowNotificationOptions notifications,
        IUserNotificationService inAppNotifications)
    {
        _store = store;
        _recommendations = recommendations;
        _emails = emails;
        _notifications = notifications;
        _inAppNotifications = inAppNotifications;
    }

    public async Task DispatchAsync(string? json, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new PermanentIntegrationException("Event JSON is required.");
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            await DispatchRootAsync(document.RootElement, cancellationToken);
        }
        catch (JsonException exception)
        {
            _store.Abandon();
            throw new PermanentIntegrationException("Event JSON is not valid.", exception);
        }
        catch (PermanentIntegrationException)
        {
            _store.Abandon();
            throw;
        }
        catch (Exception)
        {
            _store.Abandon();
            throw;
        }
    }

    public Task DispatchVolunteerAsync(
        Guid eventId,
        Guid assignmentId,
        Guid taskId,
        Guid volunteerId,
        CancellationToken cancellationToken)
    {
        if (eventId == Guid.Empty || assignmentId == Guid.Empty || volunteerId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Volunteer assignment identifiers are required.");
        }

        return NotifyAsync(new WorkflowNotice(
            eventId,
            IntegrationEventNames.VolunteerAssigned,
            IntelligenceWorkflow.VolunteerSubjectType,
            assignmentId,
            "volunteer-assigned",
            Channel: null,
            Recipient: null,
            taskId == Guid.Empty ? null : taskId.ToString("D")),
            cancellationToken);
    }

    private async Task DispatchRootAsync(JsonElement root, CancellationToken cancellationToken)
    {
        if (TryGetString(root, "payloadJson", out var payloadJson))
        {
            using var inner = JsonDocument.Parse(payloadJson);
            if (IsEnvelope(inner.RootElement))
            {
                await DispatchEnvelopeAsync(ReadEnvelope(inner.RootElement), cancellationToken);
                return;
            }

            var wrapper = ReadWrapper(root);
            await DispatchEnvelopeAsync(wrapper with { Payload = inner.RootElement }, cancellationToken);
            return;
        }

        if (IsEnvelope(root))
        {
            await DispatchEnvelopeAsync(ReadEnvelope(root), cancellationToken);
            return;
        }

        if (HasProperty(root, "assignmentId") && HasProperty(root, "volunteerId"))
        {
            var volunteer = IntegrationEventSerializer.Deserialize<VolunteerAssignedPayload>(root);
            await DispatchVolunteerAsync(
                volunteer.EventId,
                volunteer.AssignmentId,
                volunteer.TaskId,
                volunteer.VolunteerId,
                cancellationToken);
            return;
        }

        throw new PermanentIntegrationException("Event type is required.");
    }

    private async Task DispatchEnvelopeAsync(IncomingEvent incoming, CancellationToken cancellationToken)
    {
        var eventType = Canonical(incoming.EventType);
        if (eventType is null || eventType == IntegrationEventNames.AiRecommendationGenerated)
        {
            return;
        }

        if (incoming.EventVersion != IntelligenceWorkflow.SupportedEventVersion)
        {
            throw new PermanentIntegrationException("Only event version 1 is supported.");
        }

        if (incoming.MessageId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Message ID is required.");
        }

        switch (eventType)
        {
            case IntegrationEventNames.AssistanceRequestSubmitted:
                await RecommendAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.AiRecommendationReviewed:
                await RecordReviewAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.ResourceAllocated:
                await NotifyResourceAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.ShelterAssigned:
                await NotifyShelterAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.VolunteerAssigned:
                var volunteer = IntegrationEventSerializer.Deserialize<VolunteerAssignedPayload>(incoming.Payload);
                await DispatchVolunteerAsync(
                    incoming.MessageId,
                    volunteer.AssignmentId,
                    volunteer.TaskId,
                    volunteer.VolunteerId,
                    cancellationToken);
                return;
            case IntegrationEventNames.NotificationRequested:
                await NotifyRequestedAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.VolunteerParticipationRequested:
                await VolunteerParticipationRequestedAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.VolunteerAssignmentConfirmed:
                await VolunteerAssignmentConfirmedAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.VolunteerAssignmentCancelled:
                await VolunteerAssignmentCancelledAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.VolunteerApplicationDecision:
                await VolunteerApplicationDecisionAsync(incoming, cancellationToken);
                return;
            case IntegrationEventNames.AlertPublished:
                await AlertPublishedAsync(incoming, cancellationToken);
                return;
            default:
                return;
        }
    }

    private async Task RecommendAsync(IncomingEvent incoming, CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<AssistanceRequestSubmittedPayload>(incoming.Payload);
        if (payload.AssistanceRequestId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Assistance request ID is required.");
        }

        if (payload.PeopleAffected < 0)
        {
            throw new PermanentIntegrationException("People affected cannot be negative.");
        }

        await _store.ExecuteAsync(async () =>
        {
            if (await _store.HasInboxAsync(incoming.MessageId, IntelligenceWorkflow.ConsumerName, cancellationToken))
            {
                return;
            }

            // AssistanceRequestSubmitted carries people affected and does not carry urgency.
            var recommendation = await _recommendations.RecommendAsync(
                new RecommendationRequest(
                    payload.AssistanceRequestId,
                    IntelligenceWorkflow.AssistanceSubjectType,
                    RecommendationKind.Priority,
                    Urgency: null,
                    payload.PeopleAffected,
                    CoverageRatio: null),
                cancellationToken);

            var correlationId = CorrelationText(incoming);
            var audit = new AuditRecord(
                IntelligenceWorkflow.ActorId,
                "recommendation.recorded",
                recommendation.SubjectType,
                recommendation.SubjectId,
                string.Format(
                    CultureInfo.InvariantCulture,
                    "recommendationId={0};provider={1};version={2};priority={3};score={4};confidence={5:0.0000};sourceEvent={6}",
                    recommendation.Id,
                    recommendation.ProviderName,
                    recommendation.ProviderVersion,
                    recommendation.Priority,
                    recommendation.Score?.ToString("0.0000", CultureInfo.InvariantCulture) ?? "none",
                    recommendation.Confidence,
                    incoming.MessageId),
                correlationId);
            var inbox = new InboxMessage(
                incoming.MessageId,
                IntegrationEventNames.AssistanceRequestSubmitted,
                incoming.EventVersion,
                IntelligenceWorkflow.ConsumerName);

            await _store.AddRecommendationAsync(
                recommendation,
                audit,
                inbox,
                saved => CreateGeneratedOutbox(saved, incoming, correlationId),
                cancellationToken);
        }, cancellationToken);
    }

    private static OutboxMessage CreateGeneratedOutbox(
        Recommendation saved,
        IncomingEvent incoming,
        string correlationId)
    {
        var versionBytes = saved.RowVersion is { Length: > 0 }
            ? saved.RowVersion
            : saved.Id.ToByteArray();
        var generatedId = Guid.NewGuid();
        var occurredAt = saved.CreatedAtUtc.Kind == DateTimeKind.Local
            ? saved.CreatedAtUtc.ToUniversalTime()
            : DateTime.SpecifyKind(saved.CreatedAtUtc, DateTimeKind.Utc);
        var envelope = new
        {
            messageId = generatedId,
            eventType = IntegrationEventNames.AiRecommendationGenerated,
            eventVersion = IntelligenceWorkflow.SupportedEventVersion,
            occurredAtUtc = occurredAt,
            correlationId = incoming.CorrelationId == Guid.Empty ? incoming.MessageId : incoming.CorrelationId,
            causationId = incoming.MessageId,
            producer = IntelligenceWorkflow.ProducerName,
            payload = new AiRecommendationGeneratedPayload(
                saved.Id,
                Convert.ToBase64String(versionBytes),
                saved.SubjectType,
                saved.SubjectId,
                saved.Kind.ToString(),
                saved.ProviderName,
                saved.ProviderVersion,
                saved.Confidence,
                saved.Priority is null ? null : (int)saved.Priority.Value,
                saved.Score,
                saved.Explanation,
                occurredAt)
        };

        return new OutboxMessage(
            generatedId,
            IntegrationEventNames.AiRecommendationGenerated,
            IntelligenceWorkflow.SupportedEventVersion,
            IntegrationEventSerializer.Serialize(envelope),
            correlationId,
            IntelligenceWorkflow.ProducerName,
            occurredAt);
    }

    private async Task RecordReviewAsync(IncomingEvent incoming, CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<AiRecommendationReviewedPayload>(incoming.Payload);
        if (payload.IntelligenceRecommendationId == Guid.Empty || payload.ReviewedByUserId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Recommendation and reviewer identifiers are required.");
        }

        if (!TryParseDecision(payload.HumanDecision, out var decision))
        {
            throw new PermanentIntegrationException("Human decision must be Approved, Modified, Rejected, or Deferred.");
        }

        await _store.ExecuteAsync(async () =>
        {
            if (await _store.HasInboxAsync(incoming.MessageId, IntelligenceWorkflow.ConsumerName, cancellationToken))
            {
                return;
            }

            var recommendation = await _store.GetRecommendationAsync(
                payload.IntelligenceRecommendationId,
                cancellationToken);
            if (recommendation is null)
            {
                throw new RecommendationNotReadyException(payload.IntelligenceRecommendationId);
            }

            var inbox = new InboxMessage(
                incoming.MessageId,
                IntegrationEventNames.AiRecommendationReviewed,
                incoming.EventVersion,
                IntelligenceWorkflow.ConsumerName);

            if (recommendation.Status is RecommendationStatus.Accepted or RecommendationStatus.Rejected)
            {
                await _store.AddInboxAsync(inbox, cancellationToken);
                return;
            }

            if (decision is ReviewDecision.Modified or ReviewDecision.Rejected
                && string.IsNullOrWhiteSpace(payload.OverrideReason))
            {
                throw new PermanentIntegrationException(
                    "Override reason is required when a recommendation is modified or rejected.");
            }

            var correlationId = CorrelationText(incoming);
            if (decision == ReviewDecision.Deferred)
            {
                var deferred = new AuditRecord(
                    payload.ReviewedByUserId,
                    "recommendation.deferred",
                    recommendation.SubjectType,
                    recommendation.SubjectId,
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "recommendationId={0};humanDecision=Deferred;reviewSequence={1};reviewer={2}",
                        recommendation.Id,
                        payload.ReviewSequence,
                        payload.ReviewedByUserId),
                    correlationId);
                await _store.AddAuditAndInboxAsync(deferred, inbox, cancellationToken);
                return;
            }

            var review = new HumanReview(
                recommendation.Id,
                payload.ReviewedByUserId,
                decision,
                reviewerIsAuthorised: true,
                payload.OverrideReason);
            recommendation.ApplyReview(review);
            var reason = string.IsNullOrWhiteSpace(review.OverrideReason) ? "none" : review.OverrideReason;
            var modified = payload.ModifiedPriority?.ToString(CultureInfo.InvariantCulture) ?? "none";
            var audit = new AuditRecord(
                payload.ReviewedByUserId,
                "recommendation.reviewed",
                recommendation.SubjectType,
                recommendation.SubjectId,
                string.Format(
                    CultureInfo.InvariantCulture,
                    "recommendationId={0};humanDecision={1};finalStatus={2};reviewer={3};overrideReason={4};modifiedPriority={5};reviewSequence={6}",
                    recommendation.Id,
                    decision,
                    recommendation.Status,
                    payload.ReviewedByUserId,
                    reason,
                    modified,
                    payload.ReviewSequence),
                correlationId);
            await _store.AddReviewAsync(review, audit, inbox, cancellationToken);
        }, cancellationToken);
    }

    private async Task NotifyResourceAsync(IncomingEvent incoming, CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<ResourceAllocatedPayload>(incoming.Payload);
        await NotifyAsync(new WorkflowNotice(
            incoming.MessageId,
            IntegrationEventNames.ResourceAllocated,
            IntelligenceWorkflow.AssistanceSubjectType,
            payload.AssistanceRequestId,
            payload.Succeeded ? "allocated" : "not-allocated",
            Channel: null,
            Recipient: null,
            Priority: null),
            cancellationToken);
    }

    private async Task NotifyShelterAsync(IncomingEvent incoming, CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<ShelterAssignedPayload>(incoming.Payload);
        await NotifyAsync(new WorkflowNotice(
            incoming.MessageId,
            IntegrationEventNames.ShelterAssigned,
            IntelligenceWorkflow.AssistanceSubjectType,
            payload.AssistanceRequestId,
            "shelter-assigned",
            Channel: null,
            Recipient: null,
            Priority: null),
            cancellationToken);
    }

    private async Task VolunteerParticipationRequestedAsync(
        IncomingEvent incoming,
        CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<VolunteerParticipationRequestedPayload>(incoming.Payload);
        if (payload.CoordinatorUserId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Coordinator user ID is required.");
        }

        var opportunity = string.IsNullOrWhiteSpace(payload.OpportunityName) ? "a volunteer opportunity" : payload.OpportunityName.Trim();
        var reference = string.IsNullOrWhiteSpace(payload.ReferenceNumber) ? "n/a" : payload.ReferenceNumber.Trim();

        await _store.ExecuteAsync(async () =>
        {
            if (await _store.HasInboxAsync(incoming.MessageId, IntelligenceWorkflow.ConsumerName, cancellationToken))
            {
                return;
            }

            await _inAppNotifications.CreateAsync(
                new CreateUserNotificationCommand(
                    payload.CoordinatorUserId.ToString("D"),
                    null,
                    "volunteer-participation-requested",
                    "New volunteer participation request",
                    $"A volunteer requested to join {opportunity} ({reference}).",
                    $"/operations/participation/{payload.ParticipationRequestId:D}",
                    incoming.MessageId.ToString("D")),
                cancellationToken);

            await _store.AddInboxAsync(
                new InboxMessage(
                    incoming.MessageId,
                    IntegrationEventNames.VolunteerParticipationRequested,
                    incoming.EventVersion,
                    IntelligenceWorkflow.ConsumerName),
                cancellationToken);
        }, cancellationToken);
    }

    private async Task VolunteerAssignmentConfirmedAsync(
        IncomingEvent incoming,
        CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<VolunteerAssignmentConfirmedPayload>(incoming.Payload);
        if (payload.VolunteerUserId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Volunteer user ID is required.");
        }

        var opportunity = string.IsNullOrWhiteSpace(payload.OpportunityName) ? "Volunteer assignment" : payload.OpportunityName.Trim();
        var reference = string.IsNullOrWhiteSpace(payload.ReferenceNumber) ? "n/a" : payload.ReferenceNumber.Trim();

        await _store.ExecuteAsync(async () =>
        {
            if (await _store.HasInboxAsync(incoming.MessageId, IntelligenceWorkflow.ConsumerName, cancellationToken))
            {
                return;
            }

            await _inAppNotifications.CreateAsync(
                new CreateUserNotificationCommand(
                    payload.VolunteerUserId.ToString("D"),
                    null,
                    "volunteer-assignment-confirmed",
                    "Assignment confirmed",
                    $"Your assignment for {opportunity} ({reference}) is confirmed.",
                    $"/operations/assignments/{payload.AssignmentId:D}",
                    incoming.MessageId.ToString("D")),
                cancellationToken);

            var recipient = payload.VolunteerEmail?.Trim();
            if (!string.IsNullOrWhiteSpace(recipient) && recipient.Contains('@', StringComparison.Ordinal))
            {
                var tokens = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["opportunityName"] = opportunity,
                    ["reference"] = reference,
                    ["location"] = payload.Location ?? "not supplied",
                    ["dateTime"] = payload.ScheduledAtUtc ?? "not supplied",
                    ["reportingInstructions"] = payload.ReportingInstructions ?? "not supplied",
                    ["cancelInstructions"] = payload.CancelInstructions ?? "not supplied"
                };

                try
                {
                    await _emails.SendAsync(
                        new EmailSendCommand(
                            incoming.MessageId.ToString("N"),
                            recipient,
                            EmailTemplates.AssignmentConfirmed,
                            "VolunteerAssignment",
                            payload.AssignmentId == Guid.Empty ? incoming.MessageId : payload.AssignmentId,
                            tokens),
                        IntelligenceWorkflow.ActorId,
                        incoming.MessageId.ToString("D"),
                        cancellationToken);
                }
                catch (ArgumentException exception)
                {
                    throw new PermanentIntegrationException(exception.Message, exception);
                }
                catch (EmailConflictException exception)
                {
                    throw new PermanentIntegrationException(exception.Message, exception);
                }
            }

            await _store.AddInboxAsync(
                new InboxMessage(
                    incoming.MessageId,
                    IntegrationEventNames.VolunteerAssignmentConfirmed,
                    incoming.EventVersion,
                    IntelligenceWorkflow.ConsumerName),
                cancellationToken);
        }, cancellationToken);
    }

    private async Task VolunteerAssignmentCancelledAsync(
        IncomingEvent incoming,
        CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<VolunteerAssignmentCancelledPayload>(incoming.Payload);
        if (payload.CoordinatorUserId == Guid.Empty || payload.VolunteerUserId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Coordinator and volunteer user IDs are required.");
        }

        var opportunity = string.IsNullOrWhiteSpace(payload.OpportunityName) ? "Volunteer assignment" : payload.OpportunityName.Trim();
        var reason = string.IsNullOrWhiteSpace(payload.Reason) ? "No reason was supplied." : payload.Reason.Trim();

        await _store.ExecuteAsync(async () =>
        {
            if (await _store.HasInboxAsync(incoming.MessageId, IntelligenceWorkflow.ConsumerName, cancellationToken))
            {
                return;
            }

            await _inAppNotifications.CreateAsync(
                new CreateUserNotificationCommand(
                    payload.CoordinatorUserId.ToString("D"),
                    null,
                    "volunteer-assignment-cancelled",
                    "Assignment cancelled",
                    $"{opportunity} was cancelled. {reason}",
                    $"/operations/assignments/{payload.AssignmentId:D}",
                    DeriveSourceMessageId(incoming.MessageId, "coordinator")),
                cancellationToken);

            await _inAppNotifications.CreateAsync(
                new CreateUserNotificationCommand(
                    payload.VolunteerUserId.ToString("D"),
                    null,
                    "volunteer-assignment-cancelled",
                    "Assignment cancelled",
                    $"Your assignment for {opportunity} was cancelled. {reason}",
                    $"/operations/assignments/{payload.AssignmentId:D}",
                    DeriveSourceMessageId(incoming.MessageId, "volunteer")),
                cancellationToken);

            await _store.AddInboxAsync(
                new InboxMessage(
                    incoming.MessageId,
                    IntegrationEventNames.VolunteerAssignmentCancelled,
                    incoming.EventVersion,
                    IntelligenceWorkflow.ConsumerName),
                cancellationToken);
        }, cancellationToken);
    }

    private async Task VolunteerApplicationDecisionAsync(
        IncomingEvent incoming,
        CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<VolunteerApplicationDecisionPayload>(incoming.Payload);
        if (payload.VolunteerUserId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Volunteer user ID is required.");
        }

        var decision = string.IsNullOrWhiteSpace(payload.Decision) ? "Recorded" : payload.Decision.Trim();
        var opportunity = string.IsNullOrWhiteSpace(payload.OpportunityName) ? "volunteer application" : payload.OpportunityName.Trim();

        await _store.ExecuteAsync(async () =>
        {
            if (await _store.HasInboxAsync(incoming.MessageId, IntelligenceWorkflow.ConsumerName, cancellationToken))
            {
                return;
            }

            await _inAppNotifications.CreateAsync(
                new CreateUserNotificationCommand(
                    payload.VolunteerUserId.ToString("D"),
                    null,
                    "volunteer-application-decision",
                    "Application decision",
                    $"Your {opportunity} application was {decision}.",
                    $"/operations/applications/{payload.ApplicationId:D}",
                    incoming.MessageId.ToString("D")),
                cancellationToken);

            await _store.AddInboxAsync(
                new InboxMessage(
                    incoming.MessageId,
                    IntegrationEventNames.VolunteerApplicationDecision,
                    incoming.EventVersion,
                    IntelligenceWorkflow.ConsumerName),
                cancellationToken);
        }, cancellationToken);
    }

    private async Task AlertPublishedAsync(IncomingEvent incoming, CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<AlertPublishedPayload>(incoming.Payload);
        if (!IsCriticalAlert(payload.Severity))
        {
            return;
        }

        var role = ResolveAlertRole(payload.TargetRole);
        var title = string.IsNullOrWhiteSpace(payload.Title) ? "Critical alert" : payload.Title.Trim();
        var body = string.IsNullOrWhiteSpace(payload.Body) ? "A critical alert was published." : payload.Body.Trim();

        await _store.ExecuteAsync(async () =>
        {
            if (await _store.HasInboxAsync(incoming.MessageId, IntelligenceWorkflow.ConsumerName, cancellationToken))
            {
                return;
            }

            await _inAppNotifications.CreateAsync(
                new CreateUserNotificationCommand(
                    null,
                    role,
                    "alert-published",
                    title,
                    body,
                    payload.Link,
                    incoming.MessageId.ToString("D")),
                cancellationToken);

            await _store.AddInboxAsync(
                new InboxMessage(
                    incoming.MessageId,
                    IntegrationEventNames.AlertPublished,
                    incoming.EventVersion,
                    IntelligenceWorkflow.ConsumerName),
                cancellationToken);
        }, cancellationToken);
    }

    private static string DeriveSourceMessageId(Guid messageId, string suffix)
    {
        return $"{messageId:D}:{suffix}";
    }

    private static bool IsCriticalAlert(string? severity)
    {
        return !string.IsNullOrWhiteSpace(severity)
            && severity.Trim().Equals("critical", StringComparison.OrdinalIgnoreCase);
    }

    private static string ResolveAlertRole(string? targetRole)
    {
        if (string.IsNullOrWhiteSpace(targetRole))
        {
            return "EmergencyCoordinator";
        }

        var trimmed = targetRole.Trim();
        return trimmed.Equals("CaseManager", StringComparison.OrdinalIgnoreCase)
            ? "CaseManager"
            : "EmergencyCoordinator";
    }

    private async Task NotifyRequestedAsync(IncomingEvent incoming, CancellationToken cancellationToken)
    {
        var payload = IntegrationEventSerializer.Deserialize<NotificationRequestedPayload>(incoming.Payload);
        await NotifyAsync(new WorkflowNotice(
            incoming.MessageId,
            IntegrationEventNames.NotificationRequested,
            payload.SubjectType ?? string.Empty,
            payload.SubjectId,
            string.IsNullOrWhiteSpace(payload.Decision) ? "notification" : payload.Decision.Trim(),
            payload.Channel,
            payload.Recipient,
            payload.Priority),
            cancellationToken);
    }

    private async Task NotifyAsync(WorkflowNotice notice, CancellationToken cancellationToken)
    {
        if (notice.MessageId == Guid.Empty)
        {
            throw new PermanentIntegrationException("Message ID is required.");
        }

        if (notice.SubjectId == Guid.Empty || string.IsNullOrWhiteSpace(notice.SubjectType))
        {
            throw new PermanentIntegrationException("Notification subject is required.");
        }

        if (notice.SubjectType.Trim().Length > 64)
        {
            throw new PermanentIntegrationException("Notification subject type is too long.");
        }

        var channel = notice.Channel?.Trim();
        var smsOrInApp = channel is not null
            && (channel.Equals("Sms", StringComparison.OrdinalIgnoreCase)
                || channel.Equals("InApp", StringComparison.OrdinalIgnoreCase));

        await _store.ExecuteAsync(async () =>
        {
            if (await _store.HasInboxAsync(notice.MessageId, IntelligenceWorkflow.ConsumerName, cancellationToken))
            {
                return;
            }

            var inbox = new InboxMessage(
                notice.MessageId,
                notice.EventType,
                IntelligenceWorkflow.SupportedEventVersion,
                IntelligenceWorkflow.ConsumerName);

            if (smsOrInApp)
            {
                var action = channel!.Equals("Sms", StringComparison.OrdinalIgnoreCase)
                    ? "notification.sms.not-sent"
                    : "notification.in-app.not-sent";
                var skipped = new AuditRecord(
                    IntelligenceWorkflow.ActorId,
                    action,
                    notice.SubjectType.Trim(),
                    notice.SubjectId,
                    $"messageId={notice.MessageId:D};channel={channel}",
                    notice.MessageId.ToString("D"));
                await _store.AddAuditAndInboxAsync(skipped, inbox, cancellationToken);
                return;
            }

            var recipient = string.IsNullOrWhiteSpace(notice.Recipient)
                ? _notifications.Recipient
                : notice.Recipient.Trim();
            if (!recipient.Contains('@', StringComparison.Ordinal))
            {
                throw new PermanentIntegrationException("A valid notification recipient is required.");
            }

            var tokens = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["subjectType"] = notice.SubjectType.Trim(),
                ["decision"] = notice.Decision
            };
            if (!string.IsNullOrWhiteSpace(notice.Priority))
            {
                tokens["priority"] = notice.Priority.Trim();
            }

            try
            {
                await _emails.SendAsync(
                    new EmailSendCommand(
                        notice.MessageId.ToString("N"),
                        recipient,
                        EmailTemplates.WorkflowNotice,
                        notice.SubjectType.Trim(),
                        notice.SubjectId,
                        tokens),
                    IntelligenceWorkflow.ActorId,
                    notice.MessageId.ToString("D"),
                    cancellationToken);
            }
            catch (ArgumentException exception)
            {
                throw new PermanentIntegrationException(exception.Message, exception);
            }
            catch (EmailConflictException exception)
            {
                throw new PermanentIntegrationException(exception.Message, exception);
            }

            await _store.AddInboxAsync(inbox, cancellationToken);
        }, cancellationToken);
    }

    private static IncomingEvent ReadEnvelope(JsonElement root)
    {
        var eventType = GetString(root, "eventType");
        var payload = GetProperty(root, "payload");
        if (payload.ValueKind != JsonValueKind.Object)
        {
            throw new PermanentIntegrationException("Event payload is required.");
        }

        return new IncomingEvent(
            GetGuid(root, "messageId"),
            eventType,
            GetInt(root, "eventVersion"),
            GetGuid(root, "correlationId"),
            GetGuid(root, "causationId"),
            GetString(root, "producer"),
            payload);
    }

    private static IncomingEvent ReadWrapper(JsonElement root)
    {
        var correlation = GetString(root, "correlationId");
        _ = Guid.TryParse(correlation, out var correlationId);
        return new IncomingEvent(
            GetGuid(root, "eventId"),
            GetString(root, "eventType"),
            GetInt(root, "eventVersion"),
            correlationId,
            GetGuid(root, "eventId"),
            GetString(root, "producer"),
            default);
    }

    private static bool IsEnvelope(JsonElement root)
    {
        return root.ValueKind == JsonValueKind.Object
            && HasProperty(root, "eventType")
            && HasProperty(root, "payload")
            && GetProperty(root, "payload").ValueKind == JsonValueKind.Object;
    }

    private static string? Canonical(string? eventType)
    {
        if (string.IsNullOrWhiteSpace(eventType))
        {
            return null;
        }

        var names = new[]
        {
            IntegrationEventNames.AssistanceRequestSubmitted,
            IntegrationEventNames.AiRecommendationGenerated,
            IntegrationEventNames.AiRecommendationReviewed,
            IntegrationEventNames.ResourceAllocated,
            IntegrationEventNames.ShelterAssigned,
            IntegrationEventNames.VolunteerAssigned,
            IntegrationEventNames.NotificationRequested,
            IntegrationEventNames.VolunteerParticipationRequested,
            IntegrationEventNames.VolunteerAssignmentConfirmed,
            IntegrationEventNames.VolunteerAssignmentCancelled,
            IntegrationEventNames.VolunteerApplicationDecision,
            IntegrationEventNames.AlertPublished
        };

        foreach (var name in names)
        {
            if (name.Equals(eventType.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return name;
            }
        }

        return null;
    }

    private static bool TryParseDecision(string? value, out ReviewDecision decision)
    {
        decision = default;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return Enum.TryParse(value.Trim(), ignoreCase: true, out decision) && Enum.IsDefined(decision);
    }

    private static string CorrelationText(IncomingEvent incoming)
    {
        var correlation = incoming.CorrelationId == Guid.Empty ? incoming.MessageId : incoming.CorrelationId;
        return correlation.ToString("D");
    }

    private static bool HasProperty(JsonElement element, string name)
    {
        return element.TryGetProperty(name, out _)
            || element.TryGetProperty(char.ToUpperInvariant(name[0]) + name[1..], out _);
    }

    private static bool TryGetString(JsonElement element, string name, out string value)
    {
        if (!HasProperty(element, name))
        {
            value = string.Empty;
            return false;
        }

        var property = GetProperty(element, name);
        if (property.ValueKind != JsonValueKind.String)
        {
            value = string.Empty;
            return false;
        }

        value = property.GetString() ?? string.Empty;
        return value.Length > 0;
    }

    private static JsonElement GetProperty(JsonElement element, string name)
    {
        if (element.TryGetProperty(name, out var camel))
        {
            return camel;
        }

        var pascal = char.ToUpperInvariant(name[0]) + name[1..];
        if (element.TryGetProperty(pascal, out var match))
        {
            return match;
        }

        throw new PermanentIntegrationException($"Event field {name} is required.");
    }

    private static string GetString(JsonElement element, string name)
    {
        var property = GetProperty(element, name);
        return property.ValueKind == JsonValueKind.String ? property.GetString() ?? string.Empty : string.Empty;
    }

    private static int GetInt(JsonElement element, string name)
    {
        var property = GetProperty(element, name);
        return property.TryGetInt32(out var value) ? value : 0;
    }

    private static Guid GetGuid(JsonElement element, string name)
    {
        if (!HasProperty(element, name))
        {
            return Guid.Empty;
        }

        var property = GetProperty(element, name);
        if (property.ValueKind == JsonValueKind.String && Guid.TryParse(property.GetString(), out var parsed))
        {
            return parsed;
        }

        return Guid.Empty;
    }

    private readonly record struct IncomingEvent(
        Guid MessageId,
        string EventType,
        int EventVersion,
        Guid CorrelationId,
        Guid CausationId,
        string Producer,
        JsonElement Payload);

    private readonly record struct WorkflowNotice(
        Guid MessageId,
        string EventType,
        string SubjectType,
        Guid SubjectId,
        string Decision,
        string? Channel,
        string? Recipient,
        string? Priority);
}
