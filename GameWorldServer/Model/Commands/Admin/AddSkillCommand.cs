using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Skills.Services;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "addskill")]
    public sealed class AddSkillCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            string skillName = Utility.Normalize(parameters[0]);
            if (DataManager.Instance.SkillTemplates.Contains(skillName))
            {
                SkillService.AddNewSkill(admin, skillName);
            }
        }
    }
}
