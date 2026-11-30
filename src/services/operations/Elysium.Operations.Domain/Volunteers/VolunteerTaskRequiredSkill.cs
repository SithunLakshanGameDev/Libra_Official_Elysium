using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Volunteers;

public class VolunteerTaskRequiredSkill : Entity
{
    private VolunteerTaskRequiredSkill() { }

    public VolunteerTaskRequiredSkill(Guid volunteerTaskId, Guid skillId)
    {
        VolunteerTaskId = volunteerTaskId;
        SkillId = skillId;
    }

    public Guid VolunteerTaskId { get; private set; }
    public Guid SkillId { get; private set; }
    public Skill? Skill { get; private set; }
}