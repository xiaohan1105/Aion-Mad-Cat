using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons
{
    public class ServantObject : SummonedObject<ACreatureObject>
    {
        #region Properties
        public override string MasterName => m_creator.Name;
        public override NpcObjectType NpcObjectType => NpcObjectType.Servant;
        #endregion
        public ServantObject(uint objectId, NpcTemplate template, SummonedController<ACreatureObject> controller, LocationTemplate spawnPoint, ACreatureObject creator) : base(objectId, template, controller, spawnPoint, creator, template.Level)
        {
        }
    }
}
