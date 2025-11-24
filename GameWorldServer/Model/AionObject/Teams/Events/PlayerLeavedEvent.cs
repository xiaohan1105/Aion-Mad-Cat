using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System;

namespace GameWorldServer.Model.AionObject.Teams.Events
{
    public abstract class PlayerLeavedEvent<T> : ATeamPlayerEvent<T> where T : ATemporaryPlayerTeam<PlayerTeamMember>
    {
        #region Variables
        protected LeaveType m_leaveType;
        #endregion
        public PlayerLeavedEvent(T team, PlayerObject eventPlayer, LeaveType leaveType = LeaveType.LeaveTimeout) : base(team, eventPlayer)
        {
        }
        public override bool CheckCondition() => m_team.ContainsMember(m_eventPlayer.ObjectId);
    }
}
