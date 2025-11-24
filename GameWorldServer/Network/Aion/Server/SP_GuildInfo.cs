using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Guilds;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildInfo : ServerPacket
    {
        #region Variables
        protected Guild m_guild;
        #endregion
        public SP_GuildInfo(Guild guild)
        {
            m_guild = guild;
        }
        public override void WritePacket()
        {
            WriteString(m_guild.Name);
            WriteByte(m_guild.Level);
            WriteInt(m_guild.Rank);
            WriteUShort((ushort)m_guild.DeputyPermission);//DeputyPerm
            WriteUShort((ushort)m_guild.CenturionPermission);//CenturiPerm
            WriteUShort((ushort)m_guild.LegionaryPermission);//LegionarPerm
            WriteUShort((ushort)m_guild.VolunteerPermission);//VolunteePerm
            WriteLong(m_guild.Points);
            WriteLong(0);
            WriteInt(0);
            WriteInt(0);//Territory id
            WriteInt(0);
            WriteInt(0);
            WriteString(m_guild.Description);
            WriteByte((byte)m_guild.JoinType);//Join type
            WriteUShort(m_guild.MinLvl);//Min lvl
            WriteShort(-8161);
            //announcements max 7 string and int time sec
            foreach (var announcement in m_guild.Announcements)
            {
                WriteString(announcement.Text);
                WriteInt(announcement.Date.ToUnixSec());
            }
        }
    }
}
