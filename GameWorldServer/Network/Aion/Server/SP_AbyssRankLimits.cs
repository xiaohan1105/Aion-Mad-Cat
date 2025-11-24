using Common.Network.Packets.Aion;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbyssRankLimits : ServerPacket
    {
        IEnumerable<int> m_limits;

        public SP_AbyssRankLimits(IEnumerable<int> limits)
        {
            m_limits = limits;
        }

        public override void WritePacket()
        {
            int i = 1;
            foreach (var limit in m_limits)
            {
                if (i != 1)
                    WriteLong(0);
                WriteInt(limit);
                if (i == 9)
                    WriteLong(0);
                i++;
            }
        }
    }
}
