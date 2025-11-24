using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Titles.Services;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "givetitle")]
    public sealed class GiveTitleCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            TitleService.AddTitle(admin, short.Parse(parameters[0]));
        }
    }
}
