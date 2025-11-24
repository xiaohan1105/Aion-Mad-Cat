using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "kinah")]
    public sealed class KinahCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if (parameters.Length == 0) return;

            long kinahCount;
            if(long.TryParse(parameters[0], out kinahCount))
            {
                ItemService.AddKinah(admin, kinahCount);
            }
        }
    }
}
