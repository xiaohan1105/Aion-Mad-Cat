using Common.Network.Packets.Aion;
using GameWorldServer.Model.Guilds;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildLeaveMember : ServerPacket
    {
        #region Variables
        protected GuildMember m_member;
        protected int m_messageId;
        protected string m_memberName;
        #endregion
        public SP_GuildLeaveMember(GuildMember member, int messageId = 0, string memberName = "")
        {
            m_member = member;
            m_messageId = messageId;
            m_memberName = memberName;
        }
        public override void WritePacket()
        {
            WriteUInt(m_member.PlayerId);
            WriteByte(0);   // isMember ? 1 : 0
            WriteInt(0);    // unix time for log off
            WriteInt(m_messageId);
            WriteString(m_member.Name);
            WriteString(m_memberName);
        }
    }
}
