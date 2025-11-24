using Common.Network.Packets.Aion;
using GameWorldServer.Model.Guilds;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildSelfInfo : ServerPacket
    {
        GuildMember m_member;

        public SP_GuildSelfInfo(GuildMember member)
        {
            m_member = member;
        }

        public override void WritePacket()
        {
            WriteUInt(m_member.PlayerId);
            WriteString(m_member.SelfInfo);
        }
    }
}
