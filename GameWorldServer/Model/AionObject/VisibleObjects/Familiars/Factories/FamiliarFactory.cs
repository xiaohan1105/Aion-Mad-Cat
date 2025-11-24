using GameWorldServer.Data;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Factories
{
    public sealed class FamiliarFactory
    {
        public static FamiliarObject CreateFamiliar(PlayerObject master, int familiarId)
        {
            var template = DataManager.Instance.FamiliarTemplates[familiarId];
            if (template == null) return null;
            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);

            var newFamiliar = new FamiliarObject(objectId, template, master);
            newFamiliar.Controller.SetOwner(newFamiliar);

            return newFamiliar;
        }
    }
}
