using Common.Network.Packets.Aion;
using GameWorldServer.Model.Guilds.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_GuildTabs : ClientPacket
    {
        protected int m_page;
        protected GuildHistoryTab m_tab;
        public override void ReadProcessPacket()
        {
            m_page = ReadInt();
            m_tab = (GuildHistoryTab)ReadByte();
        }

        public override void RunProcessPacket()
        {
            var guild = Connection.AionConnection().Player.Guild;
            if (guild == null) return;

            SP_GuildTabs pack = null;
            switch (m_tab)
            {
                case GuildHistoryTab.Regular:
                    pack = guild.GetHistoryPagePacket(m_page);        
                    break;
                case GuildHistoryTab.Reward:
                    pack = guild.GetRewardPagePacket(m_page);//TODO
                    break;
                case GuildHistoryTab.Warehouse:
                    pack = guild.GetWarehouseHistoryPagePacket(m_page);
                    break;
                default:
                    break;
            }

            if (pack == null) return;

            Connection.SendPacket(pack);
        }
    }
}
