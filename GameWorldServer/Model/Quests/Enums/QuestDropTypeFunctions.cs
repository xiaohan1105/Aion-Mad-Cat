using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using QuestCore.Enums;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Quests.Enums
{
    public static class QuestDropTypeFunctions
    {
        public static IEnumerable<PlayerObject> GetPlayers(this QuestDropType type, PlayerObject player)
        {
            switch (type)
            {
                case QuestDropType.OnlyOne:
                    goto default;
                case QuestDropType.EachPartyMember:
                    return player.PlayerParty?.Members.Select(m => m.Object) ?? new PlayerObject[] { player };
                case QuestDropType.EachAllianceMember:
                    return player.PlayerParty?.Alliance?.Members.Select(m => m.Object) ?? new PlayerObject[] { player };
                default:
                    return new PlayerObject[] { player };
            }
        }
    }
}
