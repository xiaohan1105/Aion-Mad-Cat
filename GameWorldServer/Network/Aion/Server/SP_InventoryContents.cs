using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_InventoryContents : ServerPacket
    {
        IEnumerable<ItemObject> m_items;
        byte m_cubeLevel;
        bool m_isFirst;

        public SP_InventoryContents()
        {
            m_items = null;
        }

        public SP_InventoryContents(bool isFirst, IEnumerable<ItemObject> items, byte cubeLevel)
        {
            m_isFirst = isFirst;
            m_items = items;
            m_cubeLevel = cubeLevel;
        }

        public override void WritePacket()
        {
            if (m_items == null)
            {
                WriteInt(0);
                WriteShort(0);
                return;
            }

            WriteBool(m_isFirst);
            WriteByte(m_cubeLevel);
            WriteBool(false);
            WriteBool(false);// popup cube on login

            WriteShort((short)m_items.Count());

            foreach (var item in m_items)
            {
                WriteUInt(item.ObjectId);
                WriteInt(item.Template.Id);
                WriteAionDescription(item.Template.Description.AionId);
                ItemPacket itemPacket = ItemPacket.CreateItemPacket(Connection.AionConnection().Player, item);
                itemPacket.WriteBlob(this);
                WriteShort(item.Slot);
                WriteBool(false);//Is Cloth
            }
        }
    }
}
