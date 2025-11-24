using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Teams.Events
{
    public abstract class ChangeLeaderEvent<T> : ATeamPlayerEvent<T> where T : ATemporaryPlayerTeam<PlayerTeamMember>
    {
        #region Vaiables
        protected PlayerObject m_oldLeader;
        #endregion
        #region Properties
        protected PlayerObject NewLeader => m_eventPlayer != null ? m_eventPlayer : m_team.Members.FirstOrDefault(m => m.Object != m_team.Leader && m.Object.Online)?.Object ?? default;
        #endregion
        public ChangeLeaderEvent(T team, PlayerObject eventPlayer = null) : base(team, eventPlayer)
        {
            m_oldLeader = team.Leader;
        }

        public override bool CheckCondition() => m_eventPlayer == null || m_eventPlayer.Online;
    }
}
