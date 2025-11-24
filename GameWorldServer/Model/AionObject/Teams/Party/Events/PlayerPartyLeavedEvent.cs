using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.Teams.Party.Enums;
using GameWorldServer.Model.AionObject.Teams.Party.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Party.Events
{
    public class PlayerPartyLeavedEvent : PlayerLeavedEvent<PlayerParty>
    {
        public PlayerPartyLeavedEvent(PlayerParty team, PlayerObject eventPlayer, LeaveType leaveType = LeaveType.Leave) : base(team, eventPlayer, leaveType)
        {
        }

        public override void HandleEvent()
        {
            m_team.RemoveMember(m_eventPlayer.ObjectId);

            m_team.DoAllMembers(m => Apply(m));

            m_eventPlayer.SendPacket(new SP_LeavePartyMember());

            switch (m_leaveType)
            {
                case LeaveType.Ban:
                case LeaveType.Leave:
                    if (m_team.OnlineMembersCount <= 1)
                    {
                        PlayerPartyService.DisbandParty(m_team.TeamId);
                    }
                    else
                    {
                        if (m_eventPlayer == m_team.Leader)
                        {
                            m_team.OnEvent(new ChangePartyLeaderEvent(m_team));
                        }
                    }
                    if (m_leaveType == LeaveType.Ban) m_eventPlayer.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_YOU_ARE_BANISHED);
                    break;
                case LeaveType.Disband:
                    m_eventPlayer.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_IS_DISPERSED);
                    break;
                default:
                    break;
            }
            m_eventPlayer.ObserverController.NotifyLeavedTeamObservers();
        }

        protected void Apply(PlayerTeamMember member)
        {
            member.Object.SendPacket(new SP_PartyMemberInfo(m_team, m_eventPlayer, PlayerPartyEvent.Leave));

            switch (m_leaveType)
            {
                case LeaveType.Ban:
                    member.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_HE_IS_BANISHED(m_eventPlayer.Name));
                    break;
                case LeaveType.Leave:
                case LeaveType.Disband:
                    member.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_HE_LEAVE_PARTY(m_eventPlayer.Name));
                    break;
                default:
                    break;
            }
        }
    }
}
