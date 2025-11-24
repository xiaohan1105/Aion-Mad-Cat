using GameWorldServer.Model.AionObject.Teams.Alliance.Enums;
using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.Teams.Party.Events;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Model.AionObject.Teams.Alliance.Events
{
    public class PlayerAllianceJoinedEvent : ATeamPlayerEvent<PlayerAlliance>
    {
        public PlayerAllianceJoinedEvent(PlayerAlliance team, PlayerObject eventPlayer) : base(team, eventPlayer)
        {
        }

        public override bool CheckCondition() => !m_team.ContainsMember(m_eventPlayer.ObjectId);

        public override void HandleEvent()
        {
            if (m_eventPlayer.InParty)
            {
                m_eventPlayer.PlayerParty.OnEvent(new PlayerPartyLeavedEvent(m_eventPlayer.PlayerParty, m_eventPlayer));
                m_team.OnEvent(new PlayerAllianceJoinedEvent(m_team, m_team.Leader));
            }

            m_team.AddMember(new PlayerTeamMember(m_eventPlayer));
            m_eventPlayer.SendPacket(new SP_AllianceInfo(m_team));
            m_eventPlayer.SendPacket(new SP_AllianceMemberInfo(m_team, m_eventPlayer, PlayerAllianceEvent.Join));
            m_eventPlayer.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FORCE_ENTERED_FORCE);

            m_eventPlayer.ObserverController.NotifyJoinedTeamObservers();

            m_team.DoAllMembers((m) =>
            {
                if (m.Object != m_eventPlayer)
                {
                    m.Object.SendPacket(new SP_AllianceMemberInfo(m_team, m_eventPlayer, PlayerAllianceEvent.Enter));
                    //INstance info TODO
                    m.Object.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FORCE_HE_ENTERED_FORCE(m_eventPlayer.Name));

                    m_eventPlayer.SendPacket(new SP_AllianceMemberInfo(m_team, m.Object, PlayerAllianceEvent.Enter));
                }
            });
        }
    }
}
