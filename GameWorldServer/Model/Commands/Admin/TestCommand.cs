using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "test")]
    public sealed class TestCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            var item = admin.Inventory.GetItem(parameters[0]);
            var item2 = admin.Inventory.GetItem(parameters[1]);
            short group = short.Parse(parameters[2]);
            admin.SendPacket(new SP_Reidentify(item.ObjectId, item.TemplateId, item2.ObjectId, group));
        }
    }
}
