using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons
{
    public class TotemObject : SummonedObject<ACreatureObject>
    {
        #region Properties
        public override string MasterName => "";
        public override NpcObjectType NpcObjectType => NpcObjectType.Totem;
        #endregion
        public TotemObject(uint objectId, NpcTemplate template, SummonedController<ACreatureObject> controller, LocationTemplate spawnPoint, ACreatureObject creator) : base(objectId, template, controller, spawnPoint, creator, template.Level)
        {
        }
    }
}
