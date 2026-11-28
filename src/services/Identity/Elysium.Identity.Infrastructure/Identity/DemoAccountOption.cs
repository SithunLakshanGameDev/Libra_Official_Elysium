namespace Elysium.Identity.Infrastructure.Identity;

public sealed class DemoAccountOptions
{
    public const string SectionName = "DemoAccounts";

    public bool Enabled { get; set; } = false;

    public string Password { get; set; } = string.Empty;
}