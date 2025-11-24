using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Titles.Services;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "removetitle")]
    public sealed class RemoveTitleCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            switch (parameters[0])
            {
                case "all":
                    TitleService.RemoveTitles(admin);
                    break;
                default:
                    TitleService.RemoveTitle(admin, short.Parse(parameters[0]));
                    break;
            }
        }
    }
}