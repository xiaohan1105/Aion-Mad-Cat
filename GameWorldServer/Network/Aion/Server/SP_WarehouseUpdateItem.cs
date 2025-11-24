using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_WarehouseUpdateItem : ServerPacket
    {
        ItemObject m_item;
        StorageType m_storageType;
        ItemUpdateType m_updateType;

        public SP_WarehouseUpdateItem(ItemObject item, StorageType storageType, ItemUpdateType updateType)
        {
            m_item = item;
            m_storageType = storageType;
            m_updateType = updateType;
        }

        public override void WritePacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            WriteUInt(m_item.ObjectId);
            WriteByte((byte)m_storageType);
            WriteAionDescription(m_item.Template.Description.AionId);
            ItemPacket packet = new ItemPacket(player, m_item);
            packet.Add(ItemBlobType.GeneralInfo);
            packet.WriteBlob(this);
            if (m_updateType >= 0)
            {
                WriteShort((short)m_updateType);
            }
        }
    }
}
