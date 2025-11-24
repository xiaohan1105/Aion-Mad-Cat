using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "enchant100")]
    public sealed class Enchant100Command
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            admin.AdminSettings.Enchant100 = parameters[0] == "1";
        }
    }
}
