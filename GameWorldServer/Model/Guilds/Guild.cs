using Common.Network.Packets.Aion;
using GameWorldServer.Database;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.Guilds.Enums;
using GameWorldServer.Model.Guilds.Requests;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GameWorldServer.Model.Guilds
{
    public class Guild : IComparable<Guild>
    {
        #region Variables
        protected DBGuild m_dBGuild;

        protected GuildMember m_brigadeGeneral;
        protected ConcurrentDictionary<uint, GuildMember> m_members;
        protected GuildEmblem m_emblem;
        protected GuildWarehouse m_warehouse;
        protected SortedSet<GuildHistory> m_histories;
        protected SortedSet<GuildAnnouncement> m_announcements;
        protected Dictionary<uint, GuildJoinRequest> m_joinRequests;
        #endregion
        #region Properties
        public DBGuild DBGuild => m_dBGuild;
        public uint Id => m_dBGuild.Id;
        public string Name => m_dBGuild.Name;
        public byte Level => m_dBGuild.Level;
        public byte Rank => m_dBGuild.Rank;
        public long Points => m_dBGuild.Points;
        public GuildMember BrigadeGeneral => m_brigadeGeneral;
        public GuildEmblem Emblem => m_emblem;
        public GuildWarehouse Warehouse => m_warehouse;
        public GuildPermission DeputyPermission  => m_dBGuild.DeputyPermission; 
        public GuildPermission CenturionPermission => m_dBGuild.CenturionPermission;
        public GuildPermission LegionaryPermission => m_dBGuild.LegionaryPermission;
        public GuildPermission VolunteerPermission => m_dBGuild.VolunteerPermission;
        public string Description => m_dBGuild.Description;
        public DateTime? DisbandDate => m_dBGuild.DisbandDate;
        public GuildJoinType JoinType => m_dBGuild.JoinType;
        public ushort MinLvl => m_dBGuild.MinLvl;
        public int MembersCount => m_members.Count;
        public IEnumerable<GuildMember> OnlineMembers => m_members.Where(m => m.Value.Online).Select(m => m.Value);
        public IEnumerable<GuildAnnouncement> Announcements => m_announcements;
        public IEnumerable<GuildHistory> Histories => m_histories;
        protected byte m_cubeLevel => (byte)(Level + 2);
        #endregion
        public Guild(DBGuild dBGuild)
        {
            m_dBGuild = dBGuild;

            m_members = new ConcurrentDictionary<uint, GuildMember>();
            m_emblem = new GuildEmblem(Id);
            m_histories = new SortedSet<GuildHistory>();
            m_announcements = new SortedSet<GuildAnnouncement>();
            m_joinRequests = new Dictionary<uint, GuildJoinRequest>();
            m_warehouse = new GuildWarehouse(this, new List<ItemObject>(), m_cubeLevel);
        }

        public Guild(DBGuild dBGuild, IEnumerable<GuildMember> members)
        {
            m_dBGuild = dBGuild;

            m_members = new ConcurrentDictionary<uint, GuildMember>(members.ToDictionary(m => m.PlayerId));
            m_brigadeGeneral = m_members.First(m => m.Value.Rank == GuildMemberRank.BrigadeGeneral).Value;
            m_emblem = new GuildEmblem(Id);
            m_histories = new SortedSet<GuildHistory>();
            m_announcements = new SortedSet<GuildAnnouncement>();
            m_joinRequests = new Dictionary<uint, GuildJoinRequest>();
            m_warehouse = new GuildWarehouse(this, new List<ItemObject>(), m_cubeLevel);
        }
        public Guild(DBGuild dBLegion, IEnumerable<GuildMember> members, GuildEmblem emblem, IEnumerable<GuildHistory> histories, IEnumerable<GuildAnnouncement> announcements, IEnumerable<GuildJoinRequest> joinRequests, IEnumerable<ItemObject> items)
        {
            m_dBGuild = dBLegion;

            m_members = new ConcurrentDictionary<uint, GuildMember>(members.ToDictionary(m => m.PlayerId));
            m_brigadeGeneral = m_members.First(m => m.Value.Rank == GuildMemberRank.BrigadeGeneral).Value;
            m_emblem = emblem;
            m_histories = new SortedSet<GuildHistory>(histories);
            m_announcements = new SortedSet<GuildAnnouncement>(announcements);
            m_joinRequests = joinRequests.ToDictionary(j => j.PlayerId);
            m_warehouse = new GuildWarehouse(this, items, m_cubeLevel);
        }
        public Guild(uint id, string name = "", byte level = 1, byte rank = 0, long points = 0, string description = "")
        {
            m_dBGuild = new DBGuild(id, name, level, rank, points, description);

            m_members = new ConcurrentDictionary<uint, GuildMember>();
            m_emblem = new GuildEmblem(Id);
            m_histories = new SortedSet<GuildHistory>();
            m_announcements = new SortedSet<GuildAnnouncement>();
            m_joinRequests = new Dictionary<uint, GuildJoinRequest>();
            m_warehouse = new GuildWarehouse(this, new List<ItemObject>(), m_cubeLevel);
        }
        public bool ContainsMember(uint playerId) => m_members.ContainsKey(playerId); 
        public bool ContainsOnlineMember(uint playerId) => m_members.ContainsKey(playerId) && m_members[playerId].Online; 
        public GuildMember GetMember(uint playerId) => m_members.ContainsKey(playerId) ? m_members[playerId] : null; 
        public GuildMember GetMember(string playerName) => m_members.FirstOrDefault(m => m.Value.Name == playerName).Value;
        #region Events
        public void OnLoginPlayer(PlayerObject player)
        {
            if (m_members.ContainsKey(player.ObjectId))
            {
                var member = m_members[player.ObjectId];
                member.Player = player;
                SendPacket(new SP_GuildMemberUpdate(member));
                SendPacket(SP_SystemMessage.STR_MSG_NOTIFY_LOGIN_GUILD(player.Name));
                SendPacket(new SP_GuildAddMember(member, true));

                player.SendPacket(new SP_GuildInfo(this));

                for (int i = 0; i <= m_members.Count / 128; i++)
                {
                    player.SendPacket(new SP_GuildMembersInfo(m_members.Skip(i * 128).Take(128).Select(m => m.Value), i == 0));
                }
            }
        }
        public void OnLogoutPlayer(PlayerObject player)
        {
            if (m_members.ContainsKey(player.ObjectId))
            {
                var member = m_members[player.ObjectId];
                member.Player = null;
                SendPacket(new SP_GuildMemberUpdate(member));
            }
        }

        public void OnAddMember(GuildMember newMember)
        {
            newMember.PlayerTemplate.GuildId = Id;
            GameDbCollection.Instance.GuildMembers.SaveObject(newMember.DBGuildMember);
            GameDbCollection.Instance.Players.SaveObject(newMember.PlayerTemplate.DBPlayer);
            if (newMember.Player != null)
            {
                newMember.Player.Guild = this;
                newMember.Player.SendPacket(new SP_GuildInfo(this));

                for (int i = 0; i <= m_members.Count / 128; i++)
                {
                    newMember.Player.SendPacket(new SP_GuildMembersInfo(m_members.Skip(i * 128).Take(128).Select(m => m.Value), i == 0));
                }
            }
            SendPacket(new SP_GuildAddMember(newMember, false, 1300260, newMember.Name), newMember.PlayerId);
            if (newMember.Player != null)
            {
                //newMember.Player.SendPacketNearbyObjects(new SP_GuildEmblemUpdate(m_emblem), true); TODO EmblemUpdate
                newMember.Player.SendPacketNearbyObjects(new SP_GuildTitleUpdate(newMember, Name), true);
            }
            SendPacket(new SP_GuildEdit(GuildEditAction.UpdateAnnoincement, this));
        }
        public void OnRemoveMember(GuildMember member)
        {
            GameDbCollection.Instance.GuildMembers.RemoveObject(member.DBGuildMember);
            AddHistory(member.Name, GuildHistoryType.Kick);
            //TODO packets
            member.SetRemoved();
            member.Player?.SendPacketNearbyObjects(new SP_GuildTitleUpdate(member, ""), true);
        }
        private void OnAddHistory(GuildHistory newHistory)
        {
            GameDbCollection.Instance.GuildHistories.SaveObject(newHistory.DBGuildHistory);
            SendPacket(new SP_GuildTabs(m_histories.Where(h => h.Tab == GuildHistoryTab.Regular)));
        }
        public void OnChangePermissions()
        {
            SendPacket(new SP_GuildEdit(GuildEditAction.ChangePermissions, this));
        }
        #endregion
        #region Actions
        public void SendPacket(ServerPacket serverPacket, uint exeptMember = 0)
        {
            foreach (var member in OnlineMembers)
            {
                if (exeptMember != member.PlayerId)
                    member.Player.SendPacket(serverPacket);
            }
        }
        public GuildMember AddMember(PlayerObject player, GuildMemberRank rank = GuildMemberRank.Volunteer)
        {
            GuildMember newMember;
            if (m_members.TryAdd(player.ObjectId, newMember = new GuildMember(Id, player, rank)))
                OnAddMember(newMember);

            if (rank == GuildMemberRank.BrigadeGeneral)
                m_brigadeGeneral = newMember;

            return newMember;
        }

        public GuildMember AddMember(PlayerTemplate template, GuildMemberRank rank = GuildMemberRank.Volunteer)
        {
            GuildMember newMember;
            if (m_members.TryAdd(template.Id, newMember = new GuildMember(Id, template, rank)))
                OnAddMember(newMember);

            if (rank == GuildMemberRank.BrigadeGeneral)
                m_brigadeGeneral = newMember;

            return newMember;
        }

        public GuildMember RemoveMember(uint playerId)
        {
            GuildMember member = null;
            if (m_members.TryRemove(playerId, out member))
                OnRemoveMember(member);

            return member;
        }
        public GuildHistory AddHistory(string name, GuildHistoryType type, GuildHistoryTab tab = GuildHistoryTab.Regular, string description = "")
        {
            GuildHistory history;
            if (m_histories.Add(history = new GuildHistory(Id, type, name, tab, description)))
                OnAddHistory(history);
            return history;
        }

        public GuildAnnouncement AddAnnouncement(string text)
        {
            GuildAnnouncement announcement;
            m_announcements.Add(announcement = new GuildAnnouncement(Id, text));
            GameDbCollection.Instance.GuildAnnouncements.SaveObject(announcement.DBGuildAnnouncement);
            return announcement;
        }
        public void InviteMember(PlayerObject inviter, string playerName)
        {
            var invited = WorldService.Instance.GetPlayer(playerName);
            if (invited == null)
            {
                inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_INVITE_NO_USER_TO_INVITE);
                return;
            }
            if (invited.ClientSetting.Deny.HasFlag(DeniedStatus.InviteGuild))
            {
                inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_REJECTED_INVITE_GUILD(playerName));
                return;
            }

            if (invited.PlayerController.Request(SP_QuestionDialog.STR_GUILD_INVITE_I_JOINED_MSGBOX, new GuildInviteRequest(inviter), 0, Name, Level.ToString(), inviter.Name))
            {
                inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_INVITE_SENT_INVITE_MSG_TO_HIM(playerName));
            }
            else
            {
                inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_INVITE_OTHER_IS_BUSY);
            }
        }
        public void LeaveMember(PlayerObject player)
        {
            var member = RemoveMember(player.ObjectId);
            if (member != null)
            {
                SendPacket(new SP_GuildLeaveMember(member, 900699));
                player.SendPacket(new SP_GuildLeaveMember(member, 1300241, Name));
            }
        }
        public void KickMember(PlayerObject player, string kickName)
        {
            var kickPlayer = WorldService.Instance.GetPlayer(kickName);
            var objectId = kickPlayer?.ObjectId ?? m_members.FirstOrDefault(m => m.Value.Name == kickName).Value.PlayerId;
            var member = RemoveMember(objectId);
            if (member != null)
            {
                SendPacket(new SP_GuildLeaveMember(member, 1300247, player.Name));
                kickPlayer?.SendPacket(new SP_GuildLeaveMember(member, 1300246, Name));
            }
        }
        public void ChangePermission(GuildPermission deputy, GuildPermission centuryon, GuildPermission legionary, GuildPermission volunteer)
        {
            m_dBGuild.DeputyPermission = deputy;
            m_dBGuild.CenturionPermission = centuryon;
            m_dBGuild.LegionaryPermission = legionary;
            m_dBGuild.VolunteerPermission = volunteer;
            OnChangePermissions();
        }
        public void AppointBrigadeGeneralRequest(PlayerObject player, string charName)
        {
            var member = GetMember(charName);
            if (member == null || !member.Online) return;

            if (!member.Player?.PlayerController.Request(SP_QuestionDialog.STR_GUILD_CHANGE_MASTER_DO_YOU_ACCEPT_OFFER, new GuildAppointBrigadeGeneralRequest(player), 0, player.Name) ?? false)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_CHANGE_MASTER_SENT_CANT_OFFER_WHEN_HE_IS_QUESTION_ASKED);
            }
        }
        public void AppointBrigadeGeneral(PlayerObject player, PlayerObject newBrigadeGeneral)
        {
            if (m_brigadeGeneral.Player != player) return;

            var oldBg = GetMember(player.ObjectId);
            var newBg = GetMember(newBrigadeGeneral.ObjectId);

            oldBg.Rank = GuildMemberRank.Centurion;
            newBg.Rank = GuildMemberRank.BrigadeGeneral;

            m_brigadeGeneral = newBg;

            SendPacket(new SP_GuildMemberUpdate(oldBg));
            SendPacket(new SP_GuildMemberUpdate(newBg, 1300273, newBg.Name));
            SendPacket(new SP_GuildEdit(GuildEditAction.UpdateAnnoincement, this));

            AddHistory(newBg.Name, GuildHistoryType.Appoined);
        }
        public void AppointCenturion(PlayerObject player, string charName, GuildMemberRank rank)
        {
            var member = GetMember(charName);
            if (member == null) return;

            member.Rank = rank;

            int messageId = 0;

            switch (rank)
            {
                case GuildMemberRank.Deputy:
                    messageId = 1400902;
                    break;
                case GuildMemberRank.Centurion:
                    messageId = 1300267;
                    break;
                case GuildMemberRank.Legionary:
                    messageId = 1300268;
                    break;
                case GuildMemberRank.Volunteer:
                    messageId = 1400903;
                    break;
            }

            SendPacket(new SP_GuildMemberUpdate(member, messageId, member.Name));
        }
        public void Refresh(PlayerObject player)
        {
            player.SendPacket(new SP_GuildInfo(this));
        }
        public void EditAnnouncement(PlayerObject player, string text)
        {
            GuildAnnouncement announcement = AddAnnouncement(text);
            SendPacket(new SP_GuildEdit(announcement));
            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_WRITE_NOTICE_DONE);
        }
        public void ChangeSefInfo(PlayerObject player, string text)
        {
            var member = GetMember(player.ObjectId);
            if (member == null) return;

            member.SelfInfo = text;
            SendPacket(new SP_GuildSelfInfo(member));
            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_WRITE_INTRO_DONE);
        }
        public void LevelUp(PlayerObject player)
        {
            //TODO kinah
            m_dBGuild.Level++;
            SendPacket(new SP_GuildEdit(GuildEditAction.ChangeLevel, this));
            SendPacket(SP_SystemMessage.STR_GUILD_EVENT_LEVELUP(Level));
        }
        public void ChangeNickname(PlayerObject player, string charName, string nickName)
        {
            var member = GetMember(charName);
            if (member == null) return;

            member.Nickname = nickName;
            SendPacket(new SP_GuildNickname(member));
        }
        public void ChangeJoinDescription(PlayerObject player, string description)
        {
            m_dBGuild.Description = description;
            SendPacket(new SP_GuildEdit(GuildEditAction.ChangeDescription, this));
        }
        public void ChangeJoinType(PlayerObject player, GuildJoinType joinType)
        {
            m_dBGuild.JoinType = joinType;
            SendPacket(new SP_GuildEdit(GuildEditAction.ChangeJoinType, this));
        }
        public void ChangeMinLevel(PlayerObject player, ushort minLvl)
        {
            m_dBGuild.MinLvl = minLvl;
            SendPacket(new SP_GuildEdit(GuildEditAction.ChangeMinLvl, this));
        }
        public void AcceptJoin(PlayerObject player, uint playerId)
        {
            if (!m_joinRequests.ContainsKey(playerId)) return;

            var request = m_joinRequests[playerId];

            request.State = GuildJoinRequestState.Accepted;

            var requester = WorldService.Instance.GetPlayer(playerId);
            
            if (requester != null)
            {
                AddMember(requester);
                GameDbCollection.Instance.GuildJoinRequests.RemoveObject(request.DBGuildJoinRequest);
            }
            else
            {
                GameDbCollection.Instance.GuildJoinRequests.SaveObject(request.DBGuildJoinRequest);
                var template = GameDbCollection.Instance.Players.Find(p => p.Id, playerId).CastObject<PlayerTemplate>();
                if (template != null)
                    AddMember(template);
            }
        }
        public void DenyJoin(PlayerObject player, uint playerId)
        {
            if (!m_joinRequests.ContainsKey(playerId)) return;

            var request = m_joinRequests[playerId];

            request.State = GuildJoinRequestState.Declined;

            var requester = WorldService.Instance.GetPlayer(playerId);

            if (requester != null)//TODO
            {
                GameDbCollection.Instance.GuildJoinRequests.RemoveObject(request.DBGuildJoinRequest);
            }
            else
            {
                GameDbCollection.Instance.GuildJoinRequests.SaveObject(request.DBGuildJoinRequest);
            }
        }
        public void AddPoint(long point)
        {
            m_dBGuild.Points += point;
        }
        public SP_GuildTabs GetHistoryPagePacket(int page)
        {
            if (page > 16) return null;

            var datas = m_histories.Where(h => h.Tab == GuildHistoryTab.Regular);

            if (datas.Count() < page * 8 || datas.Count() == 0) return null;

            return new SP_GuildTabs(datas, GuildHistoryTab.Regular, page);
        }
        public SP_GuildTabs GetRewardPagePacket(int page)
        {
            if (page > 16) return null;

            var datas = m_histories.Where(h => h.Tab == GuildHistoryTab.Reward);

            if (datas.Count() < page * 8 || datas.Count() == 0) return null;

            return new SP_GuildTabs(datas, GuildHistoryTab.Regular, page);
        }
        public SP_GuildTabs GetWarehouseHistoryPagePacket(int page)
        {
            if (page > 16) return null;

            var datas = m_histories.Where(h => h.Tab == GuildHistoryTab.Warehouse);

            if (datas.Count() < page * 8 || datas.Count() == 0) return null;

            return new SP_GuildTabs(datas, GuildHistoryTab.Warehouse, page);
        }
        #endregion
        public int CompareTo([AllowNull] Guild other) => other == null ? 1 : other.Rank == Rank ? 1 : Rank.CompareTo(other.Rank);
    }
}
