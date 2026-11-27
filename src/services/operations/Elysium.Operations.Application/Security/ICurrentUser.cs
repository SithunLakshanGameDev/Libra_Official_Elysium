using Elysium.Operations.Application.Common;

namespace Elysium.Operations.Application.Security;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    Guid? UserId { get; }
    bool IsInAnyRole(params string[] roles);
}

public static class CurrentUserExtensions
{
    // Business-logic-level authorisation (defence in depth - the API also enforces policies).
    public static void EnsureCanManageShelters(this ICurrentUser user)
    {
        if (!user.IsAuthenticated || !user.IsInAnyRole(Roles.ShelterManagers))
            throw new ForbiddenException("Only authorised shelter administrators can modify shelters.");
    }

    public static void EnsureCanReviewShelterHistory(this ICurrentUser user)
    {
        if (!user.IsAuthenticated || !user.IsInAnyRole(Roles.ShelterReviewers))
            throw new ForbiddenException("You are not authorised to view shelter history.");
    }
}

public static class VolunteerAuthExtensions
{
    public static void EnsureCanManageVolunteers(this ICurrentUser user)
    {
        if (!user.IsAuthenticated || !user.IsInAnyRole(Roles.VolunteerManagers))
            throw new ForbiddenException("Only volunteer coordinators can perform this action.");
    }
}
