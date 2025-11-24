using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.Teams.Alliance;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.Teams.Party;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Teams.Factories
{
    public class TeamFactory
    {
        public static PlayerParty CreateParty(PlayerObject leader, PlayerObject member)
        {
            var party = new PlayerParty((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Teams));
            party.InitializeTeam(new PlayerTeamMember(leader), new PlayerTeamMember(member));
            return party;
        }
        public static PlayerAlliance CreateAlliance(PlayerObject leader, PlayerObject member)
        {
            var alliance = new PlayerAlliance((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Teams));
            alliance.InitializeTeam(new PlayerTeamMember(leader), new PlayerTeamMember(member));
            return alliance;
        }
        public static PlayerParty CreateEmptyParty()
        {
            return new PlayerParty((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Teams));
        }
        public static NpcParty CreateNpcParty(string name)
        {
            return new NpcParty((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Teams), name);
        }
    }
}
