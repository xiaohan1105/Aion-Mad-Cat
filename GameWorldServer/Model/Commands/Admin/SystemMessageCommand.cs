using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "sysmsg")]
    public sealed class SystemMessageCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            int id = int.Parse(parameters[0]);
            object[] objects = new object[parameters.Length - 1];
            Array.Copy(parameters, 1, objects, 0, parameters.Length - 1);
            admin.SendPacket(new SP_SystemMessage(id, objects));
        }
    }
}
