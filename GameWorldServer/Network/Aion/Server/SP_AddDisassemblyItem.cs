using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AddDisassemblyItem : ServerPacket
    {
        ItemObject m_item;
        byte m_index;

        public SP_AddDisassemblyItem(ItemObject item, byte index)
        {
            m_item = item;
            m_index = index;
        }

        public override void WritePacket()
        {
            WriteUInt(m_item.ObjectId);
            WriteUInt(m_item.ObjectId);
            WriteByte(m_index);
        }
    }
}
