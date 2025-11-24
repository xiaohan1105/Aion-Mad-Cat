using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Text.RegularExpressions;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "getid")]
    public sealed class GetIdCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            var redex = Regex.Match(parameters[0], @"^\[item:(\d{9});.*\]$", RegexOptions.IgnoreCase);
            if (redex.Success)
            {
                admin.SendMessage($"Getted Id: {redex.Groups[1]}");
            }
        }
    }
}
