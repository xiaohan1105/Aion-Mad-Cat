using GameWorldServer.Model.AionObject.Teams.Alliance;
using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System;

namespace GameWorldServer.Model.AionObject.Teams.Party
{
    public class PlayerParty : ATemporaryPlayerTeam<PlayerTeamMember>
    {
        #region Variables
        protected PlayerAlliance m_alliance;
        #endregion
        #region Properties
        public override string Name => m_leader.Name;
        public override TeamType TeamType => TeamType.Group;
        public override bool IsFull => m_members.Count == 6;
        public PlayerAlliance Alliance => m_alliance;
        public bool InAlliance => m_alliance != null;
        #endregion
        public PlayerParty(uint objectId) : base(objectId)
        {
            m_alliance = null;
        }

        public override void AddMember(PlayerTeamMember member)
        {
            base.AddMember(member);
            member.Object.PlayerParty = this;
            member.Object.PlayerTemplate.TeamId = TeamId;
        }

        public override PlayerTeamMember RemoveMember(uint objectId)
        {
            var member = base.RemoveMember(objectId);
            member.Object.PlayerParty = null;
            member.Object.PlayerTemplate.TeamId = null;
            return member;
        }
        public void JoinAlliance(PlayerAlliance alliance)
        {
            m_alliance = alliance;
        }
        public void LeaveAlliance()
        {
            m_alliance = null;
        }
    }
}
