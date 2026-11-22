using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Volunteers;

/// <summary>Skill catalogue entry (e.g. First aid, Driving, Translation).</summary>
public class Skill : Entity
{
    private Skill() { } // EF Core

    public Skill(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Skill name is required.");
        Name = name.Trim();
        Description = description?.Trim();
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
}
