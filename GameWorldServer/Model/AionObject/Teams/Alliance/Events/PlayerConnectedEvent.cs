using GameWorldServer.Model.AionObject.Teams.Alliance.Enums;
using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Alliance.Events
{
    public class PlayerConnectedEvent : ATeamPlayerEvent<PlayerAlliance>
    {
        public PlayerConnectedEvent(PlayerAlliance team, PlayerObject eventPlayer) : base(team, eventPlayer)
        {
        }

        public override bool CheckCondition() => true;

        public override void HandleEvent()
        {
            m_team.RemoveMember(m_eventPlayer.ObjectId);
            m_team.AddMember(new PlayerTeamMember(m_eventPlayer));

            m_eventPlayer.SendPacket(new SP_AllianceInfo(m_team));
            m_eventPlayer.SendPacket(new SP_AllianceMemberInfo(m_team, m_eventPlayer, PlayerAllianceEvent.Reconnect));
            //TODO Brand
            m_team.DoAllMembers((m) =>
            {
                if (m.Object != m_eventPlayer)
                {
                    m.Object.SendPacket(new SP_AllianceMemberInfo(m_team, m_eventPlayer, PlayerAllianceEvent.Reconnect));
                    //TODO instance info
                    m_eventPlayer.SendPacket(new SP_AllianceMemberInfo(m_team, m.Object, PlayerAllianceEvent.Reconnect));
                }
            });
        }
    }
}
