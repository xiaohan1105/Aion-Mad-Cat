using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Events;

namespace GameWorldServer.Model.AionObject.Teams.Party.Events
{
    public class PartyDisbandEvent : ATeamPlayerEvent<PlayerParty>
    {
        public PartyDisbandEvent(PlayerParty team) : base(team, null)
        {
        }

        public override bool CheckCondition() => true;

        public override void HandleEvent()
        {
            m_team.DoAllMembers((m) =>
            {
                m_team.OnEvent(new PlayerPartyLeavedEvent(m_team, m_eventPlayer, LeaveType.Disband));
            });
        }
    }
}
