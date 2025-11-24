using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_WarehouseAddItems : ServerPacket
    {
        StorageType m_storageType;
        NewItemType m_newItemType;
        List<ItemObject> m_items;

        public SP_WarehouseAddItems(ItemObject item, StorageType storageType, NewItemType newItemType) : this(new ItemObject[] { item }, storageType, newItemType)
        {

        }
        public SP_WarehouseAddItems(IEnumerable<ItemObject> items, StorageType storageType, NewItemType newItemType)
        {
            m_items = new List<ItemObject>(items);
            m_storageType = storageType;
            m_newItemType = newItemType;
        }

        public override void WritePacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            ItemPacket packet;
            WriteByte((byte)m_storageType);
            WriteUShort((ushort)m_newItemType);
            WriteUShort((ushort)m_items.Count);
            foreach (var item in m_items)
            {
                WriteUInt(item.ObjectId);
                WriteInt(item.TemplateId);
                WriteByte(0);
                WriteAionDescription(item.Template.Description.AionId);
                packet = ItemPacket.CreateItemPacket(player, item);
                packet.WriteBlob(this);
                WriteShort(item.Slot);
            }
        }
    }
}
