using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Party.Enums;
using GameWorldServer.Model.AionObject.Teams.Party.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Party.Events
{
    public class PlayerDisconnectedEvent : ATeamPlayerEvent<PlayerParty>
    {
        public PlayerDisconnectedEvent(PlayerParty team, PlayerObject eventPlayer) : base(team, eventPlayer)
        {
        }

        public override bool CheckCondition() => m_team.ContainsMember(m_eventPlayer.ObjectId);

        public override void HandleEvent()
        {
            if (m_team.OnlineMembersCount <= 1)
            {
                PlayerPartyService.DisbandParty(m_team.TeamId);
            }
            else
            {
                if (m_team.Leader == m_eventPlayer)
                {
                    m_team.OnEvent(new ChangePartyLeaderEvent(m_team));
                }
            }

            m_team.DoAllMembers((m) =>
            {
                if (m.Object != m_eventPlayer)
                {
                    m.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_HE_BECOME_OFFLINE(m_eventPlayer.Name));
                    m.Object.SendPacket(new SP_PartyMemberInfo(m_team, m_eventPlayer, PlayerPartyEvent.Disconnected));
                }
            });
        }
    }
}
