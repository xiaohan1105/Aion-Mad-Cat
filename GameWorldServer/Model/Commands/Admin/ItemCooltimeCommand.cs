using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "itemcooltime")]
    public sealed class ItemCooltimeCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            admin.SkillList.SetNullDelaies();
            admin.PlayerController.OnRemovedSkillCooltimes();
            admin.SkillList.RemoveNullDelay();
        }
    }
}
