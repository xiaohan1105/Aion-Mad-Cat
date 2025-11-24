using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons
{
    public class TrapObject : SummonedObject<ACreatureObject>
    {
        #region Properties
        public override byte Level => m_creator?.Level ?? base.Level;
        public override string MasterName => "";
        public override NpcObjectType NpcObjectType => NpcObjectType.Trap;
        #endregion
        public TrapObject(uint objectId, NpcTemplate template, SummonedController<ACreatureObject> controller, LocationTemplate spawnPoint, ACreatureObject creator) : base(objectId, template, controller, spawnPoint, creator, template.Level)
        {
        }
    }
}
