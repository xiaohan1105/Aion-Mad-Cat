using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Guilds;
using GameWorldServer.Model.Guilds.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildEdit : ServerPacket
    {
        #region Variables
        protected GuildEditAction m_action;
        protected Guild m_guild;

        protected GuildAnnouncement m_announcement;
        #endregion
        public SP_GuildEdit(GuildAnnouncement announcement)
        {
            m_action = GuildEditAction.ChangeAnnouncement;
            m_announcement = announcement;
        }
        public SP_GuildEdit(GuildEditAction action, Guild guild)
        {
            m_action = action;
            m_guild = guild;
        }
        public override void WritePacket()
        {
            WriteByte((byte)m_action);
            switch (m_action)
            {
                case GuildEditAction.ChangeLevel:
                    WriteByte(m_guild.Level);
                    break;
                case GuildEditAction.ChangeRank:
                    WriteInt(m_guild.Rank);
                    break;
                case GuildEditAction.ChangePermissions:
                    WriteUShort((ushort)m_guild.DeputyPermission);
                    WriteUShort((ushort)m_guild.CenturionPermission);
                    WriteUShort((ushort)m_guild.LegionaryPermission);
                    WriteUShort((ushort)m_guild.VolunteerPermission);
                    break;
                case GuildEditAction.ChangePoints:
                    WriteLong(m_guild.Points);
                    break;
                case GuildEditAction.ChangeKinah:
                    WriteLong(m_guild.Warehouse.Kinah);
                    break;
                case GuildEditAction.ChangeAnnouncement:
                    WriteString(m_announcement.Text);
                    WriteInt(m_announcement.Date.ToUnixSec());
                    break;
                case GuildEditAction.Disband:
                    WriteInt(m_guild.DisbandDate.Value.ToUnixSec());
                    break;
                case GuildEditAction.Recover:
                case GuildEditAction.UpdateAnnoincement:
                case GuildEditAction.Unk:
                    break;
                case GuildEditAction.ChangeDescription:
                    WriteString(m_guild.Description);
                    break;
                case GuildEditAction.ChangeJoinType:
                    WriteByte((byte)m_guild.JoinType);
                    break;
                case GuildEditAction.ChangeMinLvl:
                    WriteUShort(m_guild.MinLvl);
                    break;
                default:
                    break;
            }
        }
    }
}
