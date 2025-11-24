using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Model.Skills.Services;
using System;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "combineskill")]
    public sealed class CombineSkillCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if (Enum.TryParse<CombineSkill>(parameters[0], true, out var combine) && ushort.TryParse(parameters[1], out var lvl))
            {
                SkillService.UpdateCombineSkill(admin, combine, lvl);
            }
        }
    }
}
