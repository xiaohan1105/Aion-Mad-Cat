using Common.Network.Packets.Aion;
using GameWorldServer.Model.Guilds.Enums;
using GameWorldServer.Model.Guilds.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Guild : ClientPacket
    {
        #region Variables
        protected GuildAction m_action;
        protected string m_text1;
        protected string m_text2;
        protected uint m_playerId;
        protected int m_rank;
        protected GuildJoinType m_joinType;
        protected ushort m_minLvl;
        protected GuildPermission[] m_permissions;
        #endregion
        public override void ReadProcessPacket()
        {
            m_action = (GuildAction)ReadByte();
            switch (m_action)
            {
                case GuildAction.Create:
                case GuildAction.Invite:
                case GuildAction.KickMember:
                case GuildAction.AppointBrigadeGeneral:
                case GuildAction.AppointCenturion:
                case GuildAction.DemoteLegionary:
                case GuildAction.EditAnnouncement:
                case GuildAction.ChangeSefInfo:
                    m_rank = ReadInt();
                    m_text1 = ReadString();
                    break;
                case GuildAction.Leave:
                case GuildAction.Refresh:
                case GuildAction.LevelUp:
                    ReadInt();
                    ReadShort();
                    break;
                case GuildAction.EditPermissions:
                    m_permissions = new GuildPermission[4];
                    m_permissions[0] = (GuildPermission)ReadUShort();
                    m_permissions[1] = (GuildPermission)ReadUShort();
                    m_permissions[2] = (GuildPermission)ReadUShort();
                    m_permissions[3] = (GuildPermission)ReadUShort();
                    break;
                case GuildAction.ChangeNickname:
                    m_text1 = ReadString();
                    m_text2 = ReadString();
                    break;
                case GuildAction.ChangeJoinDescription:
                    m_text1 = ReadString();
                    break;
                case GuildAction.ChangeJoinType:
                    m_joinType = (GuildJoinType)ReadByte();
                    break;
                case GuildAction.ChangeMinLevel:
                    m_minLvl = ReadUShort();
                    break;
                case GuildAction.AcceptJoin:
                case GuildAction.DenyJoin:
                    m_playerId = ReadUInt();
                    break;
                default:
                    break;
            }
        }
        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            switch (m_action)
            {
                case GuildAction.Create:
                    GuildService.Instance.CreateGuild(player, m_text1);
                    break;
                case GuildAction.Invite:
                    player.Guild.InviteMember(player, m_text1);
                    break;
                case GuildAction.Leave:
                    player.Guild.LeaveMember(player);
                    break;
                case GuildAction.KickMember:
                    player.Guild.KickMember(player, m_text1);
                    break;
                case GuildAction.AppointBrigadeGeneral:
                    player.Guild.AppointBrigadeGeneralRequest(player, m_text1);
                    break;
                case GuildAction.AppointCenturion:
                    player.Guild.AppointCenturion(player, m_text1, (GuildMemberRank)m_rank);
                    break;
                case GuildAction.DemoteLegionary:
                    break;
                case GuildAction.Refresh:
                    player.Guild.Refresh(player);
                    break;
                case GuildAction.EditAnnouncement:
                    player.Guild.EditAnnouncement(player, m_text1);
                    break;
                case GuildAction.ChangeSefInfo:
                    player.Guild.ChangeSefInfo(player, m_text1);
                    break;
                case GuildAction.EditPermissions:
                    player.Guild.ChangePermission(m_permissions[0], m_permissions[1], m_permissions[2], m_permissions[3]);
                    break;
                case GuildAction.LevelUp:
                    player.Guild.LevelUp(player);
                    break;
                case GuildAction.ChangeNickname:
                    player.Guild.ChangeNickname(player, m_text1, m_text2);
                    break;
                case GuildAction.ChangeJoinDescription:
                    player.Guild.ChangeJoinDescription(player, m_text1);
                    break;
                case GuildAction.ChangeJoinType:
                    player.Guild.ChangeJoinType(player, m_joinType);
                    break;
                case GuildAction.ChangeMinLevel:
                    player.Guild.ChangeMinLevel(player, m_minLvl);
                    break;
                case GuildAction.AcceptJoin:
                    player.Guild.AcceptJoin(player, m_playerId);
                    break;
                case GuildAction.DenyJoin:
                    player.Guild.DenyJoin(player, m_playerId);
                    break;
                default:
                    break;
            }
        }
    }
}
