using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "setinventorygrowth")]
    public sealed class SetInventoryGrowthCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            int var1 = int.Parse(parameters[0]);
            int var2 = int.Parse(parameters[1]);
            int var3 = int.Parse(parameters[2]);
            PlayerService.InventoryGrowth(admin, var1, var3);
        }
    }
}
