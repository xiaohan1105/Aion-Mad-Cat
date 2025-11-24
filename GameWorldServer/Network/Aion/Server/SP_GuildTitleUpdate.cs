using Common.Network.Packets.Aion;
using GameWorldServer.Model.Guilds;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildTitleUpdate : ServerPacket
    {
        #region Variables
        protected GuildMember m_member;
        protected string m_guildName;
        #endregion
        public SP_GuildTitleUpdate(GuildMember member, string guildName)
        {
            m_member = member;
            m_guildName = guildName;
        }
        public override void WritePacket()
        {
            WriteUInt(m_member.PlayerId);
            WriteUInt(m_member.GuildId);
            WriteString(m_guildName);
            WriteByte((byte)m_member.Rank);
        }
    }
}
