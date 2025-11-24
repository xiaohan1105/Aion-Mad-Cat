using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "leveldown")]
    public sealed class LevelDownCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            byte level = byte.Parse(parameters[0]);
            PlayerService.PlayerLevelDown(admin, level);
        }
    }
}
