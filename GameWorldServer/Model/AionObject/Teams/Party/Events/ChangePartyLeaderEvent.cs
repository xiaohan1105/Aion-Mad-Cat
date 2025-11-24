using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Party.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Party.Events
{
    public class ChangePartyLeaderEvent : ChangeLeaderEvent<PlayerParty>
    {
        public ChangePartyLeaderEvent(PlayerParty team, PlayerObject eventPlayer = null) : base(team, eventPlayer)
        {
        }

        public override void HandleEvent()
        {
            var newLeader = NewLeader;
            if (newLeader != default)
            {
                m_team.ChangeLeader(m_team.GetMember(newLeader.ObjectId));
                m_team.DoAllMembers((m) =>
                {
                    m.Object.SendPacket(new SP_PartyInfo(m_team));
                    if (m.Object != newLeader)
                        m.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FORCE_HE_IS_NEW_LEADER(newLeader.Name));
                    else
                        m.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FORCE_YOU_BECOME_NEW_LEADER);
                });
            }
            else
            {
                PlayerPartyService.DisbandParty(m_team.TeamId);
            }
        }
    }
}
