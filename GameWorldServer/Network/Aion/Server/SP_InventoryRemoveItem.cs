using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_InventoryRemoveItem : ServerPacket
    {
        ItemObject m_item;
        ItemRemoveType m_removeType;

        public SP_InventoryRemoveItem(ItemObject item, ItemRemoveType removeType)
        {
            m_item = item;
            m_removeType = removeType;
        }

        public override void WritePacket()
        {
            WriteUInt(m_item.ObjectId);
            WriteByte((byte)m_removeType);
        }
    }
}
