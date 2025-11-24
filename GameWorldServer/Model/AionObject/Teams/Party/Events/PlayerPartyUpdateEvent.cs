using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Party.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Party.Events
{
    public class PlayerPartyUpdateEvent : ATeamPlayerEvent<PlayerParty>
    {
        #region Variables
        protected PlayerPartyEvent m_eventType;

        public PlayerPartyUpdateEvent(PlayerParty team, PlayerObject eventPlayer, PlayerPartyEvent eventType) : base(team, eventPlayer)
        {
            m_eventType = eventType;
        }
        #endregion
        public override bool CheckCondition() => true;

        public override void HandleEvent()
        {
            m_team.DoAllMembers((m) =>
            {
                if (m.Object != m_eventPlayer)
                {
                    m.Object.SendPacket(new SP_PartyMemberInfo(m_team, m_eventPlayer, m_eventType));
                }
            });
        }
    }
}
