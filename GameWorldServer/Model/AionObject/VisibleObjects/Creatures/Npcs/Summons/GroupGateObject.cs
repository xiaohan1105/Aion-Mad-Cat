using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons
{
    public class GroupGateObject : SummonedObject<ACreatureObject>
    {
        #region Properties
        public override string MasterName => m_creator.Name;
        public override NpcObjectType NpcObjectType => NpcObjectType.GroupGate;
        #endregion
        public GroupGateObject(uint objectId, NpcTemplate template, SummonedController<ACreatureObject> controller, LocationTemplate spawnPoint, ACreatureObject creator) : base(objectId, template, controller, spawnPoint, creator, template.Level)
        {
        }
        public override bool IsEnemy(ACreatureObject target) => m_creator.IsEnemy(target);
    }
}
