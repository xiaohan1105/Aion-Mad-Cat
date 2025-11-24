using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Templates;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_DisassemblySetList : ServerPacket
    {
        ItemObject m_item;
        DisassemblySetList m_setList;

        public SP_DisassemblySetList(ItemObject item, DisassemblySetList setList)
        {
            m_item = item;
            m_setList = setList;
        }

        public override void WritePacket()
        {
            WriteUInt(m_item.ObjectId);
            WriteUInt(m_item.ObjectId);

            WriteByte((byte)m_setList.DisassembleCreates.Length);
            DisassembleCreate create;
            for (byte i = 0; i < m_setList.DisassembleCreates.Length; i++)
            {
                WriteByte(i);
                create = m_setList.DisassembleCreates[i];
                WriteInt(create.ItemTemplate.Id);
                WriteInt(create.Num);
                WriteByte((byte)(create.ItemTemplate.OptionSlotBonus > 0 ? 255 : 0));
                WriteByte((byte)(create.ItemTemplate.MaxEnchantBonus > 0 ? 255 : 0));
                WriteByte(0);
                WriteByte(0);
            }
        }
    }
}
