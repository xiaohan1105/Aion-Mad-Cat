using GameWorldServer.Model.AionObject.Teams.Alliance.Services;
using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Teams.Alliance.Events
{
    public class ChangeAllianceLeaderEvent : ChangeLeaderEvent<PlayerAlliance>
    {
        public ChangeAllianceLeaderEvent(PlayerAlliance team, PlayerObject eventPlayer = null) : base(team, eventPlayer)
        {
        }

        public override void HandleEvent()
        {
            var newLeader = m_eventPlayer != null ? m_eventPlayer : m_team.ViceCaptains.FirstOrDefault(c => c.Object.Online)?.Object ?? default;
            if (newLeader != default)
            {
                m_team.ChangeLeader(m_team.GetMember(newLeader.ObjectId));
                m_team.DoAllMembers((m) =>
                {
                    m.Object.SendPacket(new SP_AllianceInfo(m_team));
                    if (m.Object != newLeader)
                        m.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_HE_IS_NEW_LEADER(newLeader.Name));
                    else
                        m.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_YOU_BECOME_NEW_LEADER);
                });
            }
            else
            {
                PlayerAllianceService.DisbandAlliance(m_team.TeamId);
            }
            if (m_eventPlayer != null)
            {
                //AssignViceCaptainEvent to old leader
            }
        }
    }
}
