namespace Elysium.Identity.Contracts.Authentication;

public sealed record SessionResponse(string UserId, string DisplayName, string[] Roles);
