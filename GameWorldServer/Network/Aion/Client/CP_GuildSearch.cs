using Common.Network.Packets.Aion;
using GameWorldServer.Model.Guilds.Enums;
using GameWorldServer.Model.Guilds.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_GuildSearch : ClientPacket
    {
        #region Variables
        protected GuildJoinType m_type;
        protected string m_name;
        #endregion
        public override void ReadProcessPacket()
        {
            m_type = (GuildJoinType)ReadByte();
            m_name = ReadString();
        }
        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            player.SendPacket(new SP_GuildSearch(GuildService.Instance.SearchGuilds(player.Race, m_type, m_name)));
        }
    }
}
