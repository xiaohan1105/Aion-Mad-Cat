using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "levelup")]
    public sealed class LevelUpCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            byte level = byte.Parse(parameters[0]);
            PlayerService.PlayerLevelUp(admin, level);
        }
    }
}
