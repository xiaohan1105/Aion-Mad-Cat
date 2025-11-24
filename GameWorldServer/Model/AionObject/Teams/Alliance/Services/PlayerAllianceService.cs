using Common.Utilities.Patterns;
using GameWorldServer.Model.AionObject.Teams.Alliance.Events;
using GameWorldServer.Model.AionObject.Teams.Alliance.Requests;
using GameWorldServer.Model.AionObject.Teams.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Concurrent;

namespace GameWorldServer.Model.AionObject.Teams.Alliance.Services
{
    public class PlayerAllianceService : Singleton<PlayerAllianceService>
    {
        #region Variables
        protected ConcurrentDictionary<uint, PlayerAlliance> m_alliances;
        #endregion
        public PlayerAllianceService()
        {
            m_alliances = new ConcurrentDictionary<uint, PlayerAlliance>();
        }
        public static PlayerAlliance CreateAlliance(PlayerObject leader, PlayerObject member)
        {
            var alliance = TeamFactory.CreateAlliance(leader, member);
            Instance.m_alliances.TryAdd(alliance.ObjectId, alliance);
            return alliance;
        }
        public static void InviteToAllince(PlayerObject inviter, PlayerObject invited)
        {
            invited.PlayerController.Request(SP_QuestionDialog.STR_MSGBOX_FORCE_INVITE_PARTY, new PlayerAllianceInviteRequest(inviter), 0, inviter.Name);
        }

        public static void DisbandAlliance(uint teamId)
        {
            PlayerAlliance removed;
            if (Instance.m_alliances.TryRemove(teamId, out removed))
            {
                removed.OnEvent(new AllianceDisbandEvent(removed));
            }
        }
        public static void LoginPlayer(PlayerObject player, uint teamId = 0)
        {
            if (teamId != 0)
            {
                if (Instance.m_alliances.ContainsKey(teamId))
                {
                    var alliance = Instance.m_alliances[teamId];

                    alliance.OnEvent(new PlayerConnectedEvent(alliance, player));
                }
            }
        }
        public static void LogoutPlayer(PlayerObject player)
        {
            if (player.InParty && player.PlayerParty.InAlliance)
            {
                if (Instance.m_alliances.ContainsKey(player.PlayerParty.Alliance.TeamId))
                {
                    var alliance = Instance.m_alliances[player.PlayerParty.Alliance.TeamId];

                    alliance.OnEvent(new PlayerDisconnectedEvent(alliance, player));
                }
            }
        }
    }
}
