using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Skills.Services;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "resetallskill")]
    public sealed class ResetAllSkillCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            SkillService.RemoveSkills(admin, admin.SkillList.Skills);
        }
    }
}
