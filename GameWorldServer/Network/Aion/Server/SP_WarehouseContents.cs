using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.Items.Enums;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_WarehouseContents : ServerPacket
    {
        Storage m_storage;
        bool m_first;
        IEnumerable<ItemObject> m_items;

        public SP_WarehouseContents(Storage storage, IEnumerable<ItemObject> items, bool first = false)
        {
            m_storage = storage;
            m_items = items;
            m_first = first;
        }

        public override void WritePacket()
        {
            ItemPacket itemPacket;
            WriteByte((byte)m_storage.StorageType);
            WriteBool(m_first);
            WriteByte(m_storage.CubeLevel);
            WriteShort(0);
            WriteShort(m_items.Count());
            foreach (var item in m_items)
            {
                WriteUInt(item.ObjectId);
                WriteInt(item.TemplateId);
                WriteByte(0);
                WriteAionDescription(item.Template.Description.AionId);
                itemPacket = ItemPacket.CreateItemPacket(Connection.AionConnection().Player, item);
                itemPacket.WriteBlob(this);
                WriteShort(item.Slot);
            }
        }
    }
}
