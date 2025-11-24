using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "classup", "changeclass")]
    public sealed class ChangeClassCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            PlayerClass newClass;
            if (Enum.TryParse(parameters[0], true, out newClass))
            {
                admin.PlayerTemplate.Class = newClass;
                admin.SendPacket(new SP_PlayerStats());
                admin.SendMessage("You have successfuly switched class");
            }
            else
            {
                admin.SendMessage("Invalid class switch chosen!");
            }
        }
    }
}
