using Common.Network.Packets.Aion;
using GameWorldServer.Model.Quests;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_UncompletedQuests : ServerPacket
    {
        IEnumerable<PlayerQuest> m_quests;
        byte m_table;

        public SP_UncompletedQuests(byte table, IEnumerable<PlayerQuest> quests)
        {
            m_table = table;
            m_quests = quests;
        }

        public override void WritePacket()
        {
            WriteBool(m_table == 0);
            WriteByte(m_table);
            int size = m_quests.Count();
            WriteUShort((ushort)(size < 673 ? (-size & 0xFFFF) : size));
            foreach (var quest in m_quests)
            {
                WriteInt(quest.Id);
                WriteByte((byte)quest.State);
                WriteInt(quest.Sections);
                WriteByte(quest.CompletedCount);
            }
        }
    }
}
