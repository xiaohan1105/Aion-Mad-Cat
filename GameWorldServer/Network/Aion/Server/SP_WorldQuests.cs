using Common.Network.Packets.Aion;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_WorldQuests : ServerPacket
    {
        IEnumerable<int> m_worldQuests;

        public SP_WorldQuests(IEnumerable<int> worldQuests)
        {
            m_worldQuests = worldQuests;
        }

        public override void WritePacket()
        {
            WriteByte(0);
            WriteShort(-m_worldQuests.Count() & 0xFFFF);
            foreach (var quest in m_worldQuests)
            {
                WriteUShort((ushort)quest);
                WriteUShort(0);
            }
        }
    }
}
