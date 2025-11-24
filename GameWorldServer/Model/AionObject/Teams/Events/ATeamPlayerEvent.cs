using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.AionObject.Teams.Events
{
    public abstract class ATeamPlayerEvent<T> : ITeamEvent where T : ATemporaryPlayerTeam<PlayerTeamMember>
    {
        #region Variables
        protected readonly T m_team;
        protected readonly PlayerObject m_eventPlayer;
        #endregion
        protected ATeamPlayerEvent(T team, PlayerObject eventPlayer)
        {
            m_team = team;
            m_eventPlayer = eventPlayer;
        }

        public abstract bool CheckCondition();
        public abstract void HandleEvent();
    }
}
