using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Factories
{
    public class SummonFactory
    {
        public static SummonObject CreateSummon(int templateId, PlayerObject master, int lifeTime = 0)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(templateId)) return null;
            var template = DataManager.Instance.NpcTemplates[templateId];
            return CreateSummon(template, master, lifeTime);
        }
        public static SummonObject CreateSummon(string templateName, PlayerObject master, int lifeTime = 0)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];
            return CreateSummon(template, master, lifeTime);
        }
        static SummonObject CreateSummon(NpcTemplate template, PlayerObject master, int lifeTime)
        {
            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);
            var newSummon = new SummonObject(objectId, template, master, lifeTime);
            newSummon.Controller.SetOwner(newSummon);

            return newSummon;
        }
    }
}
