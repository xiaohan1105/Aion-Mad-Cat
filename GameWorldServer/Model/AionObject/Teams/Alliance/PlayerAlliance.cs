using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Factories;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.Teams.Party;
using GameWorldServer.Model.AionObject.Teams.Party.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Teams.Alliance
{
    public class PlayerAlliance : ATemporaryPlayerTeam<PlayerTeamMember>
    {
        #region Variables
        protected ConcurrentDictionary<uint, PlayerParty> m_partis;
        protected ConcurrentDictionary<uint, PlayerTeamMember> m_viceCaptains;
        #endregion
        #region Properties
        public override TeamType TeamType => TeamType.Alliance;

        public override bool IsFull => m_partis.All(p => p.Value.IsFull);

        public override string Name => string.Empty;

        public override IEnumerable<PlayerTeamMember> Members => m_partis.SelectMany(p => p.Value.Members);

        public override IEnumerable<PlayerTeamMember> OnlineMembers => m_partis.SelectMany(p => p.Value.OnlineMembers);

        public override int OnlineMembersCount => m_partis.Sum(p => p.Value.OnlineMembersCount);
        public IEnumerable<PlayerParty> Parties => m_partis.Values;
        public IEnumerable<PlayerTeamMember> ViceCaptains => m_viceCaptains.Values;
        public short PartyCount => (short)m_partis.Count;
        protected PlayerParty FreeParty => m_partis.FirstOrDefault(p => !p.Value.IsFull).Value ?? default;
        #endregion
        public PlayerAlliance(uint objectId) : base(objectId)
        {
            m_partis = new ConcurrentDictionary<uint, PlayerParty>();
        }
        public override void InitializeTeam(PlayerTeamMember leader, PlayerTeamMember member)
        {
            if (leader.Object.InParty)
            {
                m_partis.TryAdd(leader.Object.PlayerParty.TeamId, leader.Object.PlayerParty);
                m_viceCaptains.TryAdd(leader.Object.PlayerParty.TeamId, leader);
                leader.Object.PlayerParty.JoinAlliance(this);
            }
            PlayerParty empty;
            while (m_partis.Count < 4)
            {
                empty = PlayerPartyService.CreateEmptyParty();
                m_partis.TryAdd(empty.TeamId, empty);
                m_viceCaptains.TryAdd(empty.TeamId, null);
                empty.JoinAlliance(this);
            }
            base.InitializeTeam(leader, member);
        }
        public override void AddMember(PlayerTeamMember member)
        {
            FreeParty.AddMember(member);
        }

        public override bool ContainsMember(uint objectId)
        {
            return m_partis.Any(p => p.Value.ContainsMember(objectId));
        }

        public override PlayerTeamMember GetMember(uint objectId)
        {
            foreach (var party in m_partis)
            {
                if (party.Value.ContainsMember(objectId))
                {
                    return party.Value.GetMember(objectId);
                }
            }
            return null;
        }

        public override PlayerTeamMember RemoveMember(uint objectId)
        {
            foreach (var party in m_partis)
            {
                if (party.Value.ContainsMember(objectId))
                {
                    return party.Value.RemoveMember(objectId);
                }
            }
            return null;
        }
        public override void DoAllMembers(Action<PlayerTeamMember> action)
        {
            foreach (var party in m_partis)
            {
                party.Value.DoAllMembers(action);
            }
        }
    }
}
