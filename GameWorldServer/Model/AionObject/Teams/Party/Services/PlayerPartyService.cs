using Common.Utilities.Patterns;
using GameWorldServer.Model.AionObject.Teams.Alliance.Services;
using GameWorldServer.Model.AionObject.Teams.Factories;
using GameWorldServer.Model.AionObject.Teams.Party.Events;
using GameWorldServer.Model.AionObject.Teams.Party.Requests;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Concurrent;

namespace GameWorldServer.Model.AionObject.Teams.Party.Services
{
    public class PlayerPartyService : Singleton<PlayerPartyService>
    {
        #region Variables
        protected ConcurrentDictionary<uint, PlayerParty> m_parties;
        #endregion
        public PlayerPartyService()
        {
            m_parties = new ConcurrentDictionary<uint, PlayerParty>();
        }
        public static PlayerParty CreateParty(PlayerObject leader, PlayerObject member)
        {
            var party = TeamFactory.CreateParty(leader, member);
            Instance.m_parties.TryAdd(party.ObjectId, party);
            return party;
        }
        public static PlayerParty CreateEmptyParty()
        {
            var party = TeamFactory.CreateEmptyParty();
            Instance.m_parties.TryAdd(party.ObjectId, party);
            return party;
        }
        public static void InviteToParty(PlayerObject inviter, PlayerObject invited)
        {
            invited.PlayerController.Request(SP_QuestionDialog.STR_PARTY_DO_YOU_ACCEPT_INVITATION, new PlayerPartyInviteRequest(inviter), 0, inviter.Name);
        }
        public static void DisbandParty(uint teamId)
        {
            PlayerParty removed;
            if (Instance.m_parties.TryRemove(teamId, out removed))
            {
                if (removed.InAlliance)
                    removed.OnEvent(new PartyDisbandEvent(removed));
                else
                    removed.OnEvent(new PartyDisbandEvent(removed));
            }
        }

        public static void LoginPlayer(PlayerObject player)
        {
            if (player.PlayerTemplate.TeamId.HasValue)
            {
                if (Instance.m_parties.ContainsKey(player.PlayerTemplate.TeamId.Value))
                {
                    var party = Instance.m_parties[player.PlayerTemplate.TeamId.Value];

                    if (party.InAlliance)
                        PlayerAllianceService.LoginPlayer(player, party.Alliance.TeamId);
                    else
                        party.OnEvent(new PlayerConnectedEvent(party, player));
                }
                else
                {
                    player.PlayerTemplate.TeamId = null;
                }
            }
        }
        public static void LogoutPlayer(PlayerObject player)
        {
            if (player.PlayerTemplate.TeamId.HasValue)
            {
                if (Instance.m_parties.ContainsKey(player.PlayerTemplate.TeamId.Value))
                {
                    var party = Instance.m_parties[player.PlayerTemplate.TeamId.Value];

                    if (party.InAlliance)
                        PlayerAllianceService.LogoutPlayer(player);
                    else
                        party.OnEvent(new PlayerDisconnectedEvent(party, player));
                }
                else
                {
                    player.PlayerTemplate.TeamId = null;
                }
            }
        }
    }
}
