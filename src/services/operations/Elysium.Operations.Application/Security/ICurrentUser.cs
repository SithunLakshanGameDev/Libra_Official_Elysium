using Elysium.Operations.Application.Common;

namespace Elysium.Operations.Application.Security;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    Guid? UserId { get; }
    string? Email { get; }
    bool IsInAnyRole(params string[] roles);
}

public static class CurrentUserExtensions
{
    // Business-logic-level authorisation (defence in depth - the API also enforces policies).
    public static void EnsureCanManageShelterCatalog(this ICurrentUser user)
    {
        if (!user.IsAuthenticated || !user.IsInAnyRole(Roles.ShelterCatalogManagers))
            throw new ForbiddenException("Only emergency coordinators can manage shelter catalog metadata.");
    }

    public static void EnsureCanManageShelterAdministrators(this ICurrentUser user)
    {
        if (!user.IsAuthenticated || !user.IsInAnyRole(Roles.ShelterAdministratorManagers))
            throw new ForbiddenException("Only emergency coordinators can assign shelter administrators.");
    }

    /// <summary>Role gate only; call <see cref="ShelterAuth.EnsureActiveAssignmentAsync"/> for shelter-scoped operations.</summary>
    public static void EnsureShelterOperationalRole(this ICurrentUser user)
    {
        if (!user.IsAuthenticated || !user.IsInAnyRole(Roles.ShelterOperationalRoles))
            throw new ForbiddenException("Only shelter administrators can perform operational shelter updates.");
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

    public static void EnsureVerifiedVolunteer(this ICurrentUser user)
    {
        if (!user.IsAuthenticated)
            throw new ForbiddenException("Authentication required.");
    }
}