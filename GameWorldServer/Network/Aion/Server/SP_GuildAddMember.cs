using Common.Network.Packets.Aion;
using GameWorldServer.Config.Model;
using GameWorldServer.Model.Guilds;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildAddMember : ServerPacket
    {
        #region Variables
        protected GuildMember m_member;
        protected bool m_isGuildMember;
        protected int m_messageId;
        protected string m_message;
        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="member"></param>
        /// <param name="isGuildMember">true => player is member, false => player is new member</param>
        /// <param name="messageId"></param>
        /// <param name="message"></param>
        public SP_GuildAddMember(GuildMember member, bool isGuildMember = false, int messageId = 0, string message = "")
        {
            m_member = member;
            m_isGuildMember = isGuildMember;
            m_messageId = messageId;
            m_message = message;
        }
        public override void WritePacket()
        {
            WriteUInt(m_member.PlayerId);
            WriteString(m_member.Name);
            WriteByte((byte)m_member.Rank);
            WriteBool(m_isGuildMember);
            WriteByte((byte)m_member.Class);
            WriteByte(m_member.Level);
            WriteInt(m_member.WorldId);
            WriteInt(GameConfig.Instance.ServerId);
            WriteInt(0);
            WriteByte(0);
            WriteInt(m_messageId);
            WriteString(m_message);
        }
    }
}
