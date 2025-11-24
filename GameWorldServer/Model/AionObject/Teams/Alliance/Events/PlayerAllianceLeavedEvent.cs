using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.Teams.Alliance.Enums;
using GameWorldServer.Model.AionObject.Teams.Alliance.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Alliance.Events
{
    public class PlayerAllianceLeavedEvent : PlayerLeavedEvent<PlayerAlliance>
    {
        public PlayerAllianceLeavedEvent(PlayerAlliance team, PlayerObject eventPlayer, LeaveType leaveType = LeaveType.Leave) : base(team, eventPlayer, leaveType)
        {
        }

        public override void HandleEvent()
        {
            m_team.RemoveMember(m_eventPlayer.ObjectId);

            m_team.DoAllMembers(m => Apply(m));

            if (m_eventPlayer.Online)
                m_eventPlayer.SendPacket(new SP_LeavePartyMember());

            switch (m_leaveType)
            {
                case LeaveType.Ban:
                case LeaveType.Leave:
                case LeaveType.LeaveTimeout:
                    if (m_team.OnlineMembersCount <= 1)
                    {
                        PlayerAllianceService.DisbandAlliance(m_team.TeamId);
                    }
                    else
                    {
                        if (m_eventPlayer == m_team.Leader)
                        {
                            m_team.OnEvent(new ChangeAllianceLeaderEvent(m_team));
                        }
                    }
                    if (m_leaveType == LeaveType.Ban) m_eventPlayer.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FORCE_BAN_ME("Banned person name"));
                    break;
                case LeaveType.Disband:
                    m_eventPlayer.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_ALLIANCE_DISPERSED);
                    break;
                default:
                    break;
            }
            m_eventPlayer.ObserverController.NotifyLeavedTeamObservers();
        }

        protected void Apply(PlayerTeamMember member)
        {
            member.Object.SendPacket(new SP_AllianceMemberInfo(m_team, m_eventPlayer, PlayerAllianceEvent.Leave));
            member.Object.SendPacket(new SP_AllianceInfo(m_team));

            switch (m_leaveType)
            {
                case LeaveType.Ban:
                    member.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FORCE_BAN_HIM("Banned person name" ,m_eventPlayer.Name));
                    break;
                case LeaveType.Leave:
                case LeaveType.LeaveTimeout:
                    member.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_ALLIANCE_HE_LEAVED_PARTY(m_eventPlayer.Name));
                    break;
                case LeaveType.Disband:
                    member.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_ALLIANCE_DISPERSED);
                    break;
                default:
                    break;
            }
        }
    }
}
