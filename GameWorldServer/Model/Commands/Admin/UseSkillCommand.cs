using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "useskill")]
    public sealed class UseSkillCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            SkillTemplate template = null;
            int skillId;
            if (!int.TryParse(parameters[0], out skillId))
                template = DataManager.Instance.SkillTemplates.GetData(Utility.Normalize(parameters[0]));
            else
                template = DataManager.Instance.SkillTemplates.GetData(skillId);

            if (template == null) return;

            if (admin.Target == null)
            {
                UseSKill(template, admin, admin);
            }
            else if (admin.Target is ACreatureObject)
            {
                UseSKill(template, admin.Target as ACreatureObject, admin);
            }
        }
        static void UseSKill(SkillTemplate template, ACreatureObject creature, ACreatureObject target = null)
        {
            SkillService.GetSkill(creature, template, target?.ObjectId ?? 0)?.UseSkill();
        }
    }
}
