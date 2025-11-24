using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Guilds;
using GameWorldServer.Model.Guilds.Enums;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildTabs : ServerPacket
    {
        #region Variables
        protected IEnumerable<GuildHistory> m_histories;
        protected GuildHistoryTab m_tab;
        protected int m_page;
        #endregion
        public SP_GuildTabs(IEnumerable<GuildHistory> histories, GuildHistoryTab tab = GuildHistoryTab.Regular, int page = 0)
        {
            m_histories = histories;
            m_tab = tab;
            m_page = page;
        }

        public override void WritePacket()
        {
            int size = m_histories.Count();

            if (size < m_page * 8)
                return;

            int hisSize = size - (m_page * 8);
            if (size > (m_page + 1) * 8)
                hisSize = 8;

            WriteInt(size);
            WriteInt(m_page);
            WriteInt(hisSize);

            int i = 0;
            foreach (var history in m_histories)
            {
                if (i >= (m_page * 8) && i <= (8 + (m_page * 8)))
                {
                    WriteInt(history.Date.ToUnixSec());
                    WriteByte((byte)history.Type);
                    WriteByte(0);
                    WriteString(history.Name, 64);
                    WriteShort(0);// separator
                    WriteString(history.Description, 64);
                    WriteInt(0);
                }
                i++;
                if (i >= (8 + (m_page * 8)))
                {
                    break;
                }
            }

            WriteByte((byte)m_tab);
            WriteByte(0);
        }
    }
}
