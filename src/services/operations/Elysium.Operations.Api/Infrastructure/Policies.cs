namespace Elysium.Operations.Api.Infrastructure;

public static class Policies
{
    public const string ManageShelterCatalog = "ManageShelterCatalog";
    public const string ManageShelterOperations = "ManageShelterOperations";
    public const string ManageShelterAdministrators = "ManageShelterAdministrators";
    /// <summary>Legacy name; maps to operational roles (assignment enforced in services).</summary>
    public const string ManageShelters = ManageShelterOperations;
    public const string ReviewShelterHistory = "ReviewShelterHistory";
    public const string ManageVolunteers = "ManageVolunteers";
}
