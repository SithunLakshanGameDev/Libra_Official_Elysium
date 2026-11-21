using Elysium.Intelligence.Domain.Notifications;

namespace Elysium.Intelligence.Application.Notifications;

public sealed record NotificationMessage(
    NotificationChannel Channel,
    string Recipient,
    string SubjectType,
    Guid SubjectId,
    string? PayloadSummary);
