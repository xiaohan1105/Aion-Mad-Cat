using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Config.Model;
using GameWorldServer.Model.Guilds;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildMembersInfo : ServerPacket
    {
        #region Variables
        protected IEnumerable<GuildMember> m_members;
        protected bool m_first;
        #endregion
        public SP_GuildMembersInfo(IEnumerable<GuildMember> members, bool first = false)
        {
            m_members = members;
            m_first = first;
        }
        public override void WritePacket()
        {
            WriteBool(m_first);
            WriteUShort((ushort)m_members.Count());
            foreach (var member in m_members)
            {
                WriteUInt(member.PlayerId);
                WriteString(member.Name);
                WriteByte((byte)member.Class);
                WriteInt(member.Level);
                WriteByte((byte)member.Rank);
                WriteInt(member.WorldId);
                WriteBool(member.Online);
                WriteString(member.SelfInfo);
                WriteString(member.Nickname);
                WriteInt(member.PlayerTemplate.LastOnlineTime.ToUnixSec());
                WriteInt(0);
                WriteInt(0);
                WriteInt(GameConfig.Instance.ServerId);
            }
        }
    }
}
