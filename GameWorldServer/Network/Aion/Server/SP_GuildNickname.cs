using Common.Network.Packets.Aion;
using GameWorldServer.Model.Guilds;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildNickname : ServerPacket
    {
        GuildMember m_member;

        public SP_GuildNickname(GuildMember member)
        {
            m_member = member;
        }

        public override void WritePacket()
        {
            WriteUInt(m_member.PlayerId);
            WriteString(m_member.Nickname);
        }
    }
}
