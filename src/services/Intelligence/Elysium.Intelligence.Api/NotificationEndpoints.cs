using System.Security.Claims;
using Elysium.Intelligence.Application.Notifications;
using Microsoft.AspNetCore.Authorization;

namespace Elysium.Intelligence.Api;

public static class NotificationEndpoints
{
    private static readonly string[] StaffRoles =
    [
        "Coordinator",
        "Reviewer",
        "Auditor",
        "EmergencyCoordinator",
        "CaseManager",
        "VolunteerManager",
        "ShelterAdministrator"
    ];

    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/notifications")
            .WithTags("Notifications")
            .RequireAuthorization();

        group.MapGet("/me", ListMine)
            .WithName("ListMyNotifications");

        group.MapPost("/{id:guid}/read", MarkRead)
            .WithName("MarkNotificationRead");

        group.MapPost("/read-all", MarkAllRead)
            .WithName("MarkAllNotificationsRead");

        return app;
    }

    private static async Task<IResult> ListMine(
        IUserNotificationService notifications,
        ClaimsPrincipal user,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(user, out var userId))
        {
            return ApiProblems.Unauthorized(http, "A valid user identity is required.");
        }

        var roles = GetRoles(user);
        var items = await notifications.ListForUserAsync(userId, roles, cancellationToken);
        return Results.Ok(items);
    }

    private static async Task<IResult> MarkRead(
        Guid id,
        IUserNotificationService notifications,
        ClaimsPrincipal user,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(user, out var userId))
        {
            return ApiProblems.Unauthorized(http, "A valid user identity is required.");
        }

        try
        {
            await notifications.MarkReadAsync(userId, id, cancellationToken);
            return Results.NoContent();
        }
        catch (ArgumentException exception)
        {
            return ApiProblems.FromArgument(http, exception);
        }
    }

    private static async Task<IResult> MarkAllRead(
        IUserNotificationService notifications,
        ClaimsPrincipal user,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(user, out var userId))
        {
            return ApiProblems.Unauthorized(http, "A valid user identity is required.");
        }

        var roles = GetRoles(user);
        try
        {
            await notifications.MarkAllReadAsync(userId, roles, cancellationToken);
            return Results.NoContent();
        }
        catch (ArgumentException exception)
        {
            return ApiProblems.FromArgument(http, exception);
        }
    }

    private static bool TryGetUserId(ClaimsPrincipal user, out string userId)
    {
        userId = user.FindFirstValue("sub")
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? string.Empty;
        return userId.Length > 0;
    }

    private static string[] GetRoles(ClaimsPrincipal user)
    {
        return user.FindAll("role")
            .Select(c => c.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public static bool IsStaffRole(string role)
    {
        return StaffRoles.Contains(role, StringComparer.OrdinalIgnoreCase);
    }
}