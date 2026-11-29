using Elysium.Operations.Domain.Volunteers;

namespace Elysium.Operations.Application.Common;

public static class AssignmentQueryExtensions
{
    public static IQueryable<TaskAssignment> WhereSeatHeld(this IQueryable<TaskAssignment> q) =>
        q.Where(a => a.Status == AssignmentStatus.PendingConfirmation
                     || a.Status == AssignmentStatus.Confirmed
                     || a.Status == AssignmentStatus.InfoRequested);

    public static bool HoldsSeat(this AssignmentStatus status) =>
        status is AssignmentStatus.PendingConfirmation
            or AssignmentStatus.Confirmed
            or AssignmentStatus.InfoRequested;
}