using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Config.Model;
using GameWorldServer.Model.Guilds;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildMemberUpdate : ServerPacket
    {
        #region Variables
        protected GuildMember m_member;
        protected int m_messageId;
        protected string m_message;
        #endregion
        public SP_GuildMemberUpdate(GuildMember member, int messageId = 0, string message = "")
        {
            m_member = member;
            m_messageId = messageId;
            m_message = message;
        }
        public override void WritePacket()
        {
            WriteUInt(m_member.PlayerId);
            WriteByte((byte)m_member.Rank);
            WriteByte((byte)m_member.Class);
            WriteByte(m_member.Level);
            WriteInt(m_member.WorldId);
            WriteBool(m_member.Online);
            WriteInt(m_member.PlayerTemplate.LastOnlineTime.ToUnixSec());//Last online
            WriteInt(GameConfig.Instance.ServerId);
            WriteInt(m_messageId);
            WriteString(m_message);
        }
    }
}
