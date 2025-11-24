using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Events;

namespace GameWorldServer.Model.AionObject.Teams.Alliance.Events
{
    public class AllianceDisbandEvent : ATeamPlayerEvent<PlayerAlliance>
    {
        public AllianceDisbandEvent(PlayerAlliance team) : base(team, null)
        {
        }

        public override bool CheckCondition() => true;

        public override void HandleEvent()
        {
            m_team.DoAllMembers((m) =>
            {
                m_team.OnEvent(new PlayerAllianceLeavedEvent(m_team, m_eventPlayer, LeaveType.Disband));
            });
        }
    }
}
