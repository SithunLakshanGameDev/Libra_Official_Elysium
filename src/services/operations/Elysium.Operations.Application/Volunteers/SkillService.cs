using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Domain.Volunteers;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Operations.Application.Volunteers;

public class SkillService(IOperationsDbContext db, ICurrentUser user) : ISkillService
{
    public async Task<IReadOnlyList<SkillDto>> ListAsync(CancellationToken ct = default)
    {
        if (!user.IsAuthenticated) throw new ForbiddenException("Authentication required.");
        var skills = await db.Skills.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct);
        return skills.Select(s => new SkillDto(s.Id, s.Name, s.Description)).ToList();
    }

    public async Task<SkillDto> CreateAsync(CreateSkillRequest r, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var name = r.Name.Trim();
        if (await db.Skills.AnyAsync(s => s.Name.ToLower() == name.ToLower(), ct))
            throw new ConflictException($"Skill '{name}' already exists.");

        var skill = new Skill(name, r.Description);
        db.Skills.Add(skill);
        await db.SaveOrConflictAsync(ct);
        return new SkillDto(skill.Id, skill.Name, skill.Description);
    }
}
