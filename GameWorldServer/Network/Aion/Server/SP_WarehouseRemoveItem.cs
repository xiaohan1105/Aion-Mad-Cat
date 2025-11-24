using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_WarehouseRemoveItem : ServerPacket
    {
        ItemObject m_item;
        StorageType m_storageType;
        ItemRemoveType m_removeType;

        public SP_WarehouseRemoveItem(ItemObject item, StorageType storageType, ItemRemoveType removeType)
        {
            m_item = item;
            m_storageType = storageType;
            m_removeType = removeType;
        }

        public override void WritePacket()
        {
            WriteByte((byte)m_storageType);
            WriteUInt(m_item.ObjectId);
            WriteByte((byte)m_removeType);
        }
    }
}
