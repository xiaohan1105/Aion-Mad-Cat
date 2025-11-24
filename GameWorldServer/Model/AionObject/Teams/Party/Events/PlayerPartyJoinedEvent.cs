using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.Teams.Party.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Party.Events
{
    public class PlayerPartyJoinedEvent : ATeamPlayerEvent<PlayerParty>
    {
        public PlayerPartyJoinedEvent(PlayerParty team, PlayerObject eventPlayer) : base(team, eventPlayer)
        {
        }

        public override bool CheckCondition() => !m_team.ContainsMember(m_eventPlayer.ObjectId);

        public override void HandleEvent()
        {
            m_team.AddMember(new PlayerTeamMember(m_eventPlayer));
            m_eventPlayer.SendPacket(new SP_PartyInfo(m_team));
            m_eventPlayer.SendPacket(new SP_PartyMemberInfo(m_team, m_eventPlayer, PlayerPartyEvent.Join));
            m_eventPlayer.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_ENTERED_PARTY);

            m_eventPlayer.ObserverController.NotifyJoinedTeamObservers();

            m_team.DoAllMembers((m) =>
            {
                if (m.Object != m_eventPlayer)
                {
                    m.Object.SendPacket(new SP_PartyMemberInfo(m_team, m_eventPlayer, PlayerPartyEvent.Enter));
                    //INstance info TODO
                    m.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_HE_ENTERED_PARTY(m_eventPlayer.Name));

                    m_eventPlayer.SendPacket(new SP_PartyMemberInfo(m_team, m.Object, PlayerPartyEvent.Enter));
                }
            });
        }
    }
}
