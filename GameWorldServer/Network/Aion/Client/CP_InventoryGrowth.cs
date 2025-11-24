using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_InventoryGrowth : ClientPacket
    {
        bool m_item;
        public override void ReadProcessPacket()
        {
            m_item = ReadBool();
        }
        public override void RunProcessPacket()
        {
            PlayerService.InventoryGrowth(Connection.AionConnection().Player, m_item);
        }
    }
}
