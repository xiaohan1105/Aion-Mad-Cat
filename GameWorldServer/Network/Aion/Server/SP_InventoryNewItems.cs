using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_InventoryNewItems : ServerPacket
    {
        NewItemType m_newItemType;
        List<ItemObject> m_items;

        public SP_InventoryNewItems(ItemObject item, NewItemType newItemType) : this(new ItemObject[] { item }, newItemType)
        {
            
        }
        public SP_InventoryNewItems(IEnumerable<ItemObject> items, NewItemType newItemType)
        {
            m_items = new List<ItemObject>(items);
            m_newItemType = newItemType;
        }

        public override void WritePacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            ItemPacket packet;
            WriteUShort((ushort)m_newItemType);
            WriteUShort((ushort)m_items.Count);
            foreach (var item in m_items)
            {
                WriteUInt(item.ObjectId);
                WriteInt(item.TemplateId);
                WriteAionDescription(item.Template.Description.AionId);
                packet = ItemPacket.CreateItemPacket(player, item);
                packet.WriteBlob(this);
                WriteShort(item.Slot);
                WriteBool(false);
            }
        }
    }
}
