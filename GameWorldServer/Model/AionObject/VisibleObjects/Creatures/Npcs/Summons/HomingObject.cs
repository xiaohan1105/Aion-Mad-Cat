using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.World.Templates;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons
{
    public class HomingObject : SummonedObject<ACreatureObject>
    {
        #region Variables
        protected byte m_attackCount;
        #endregion
        #region Properties
        public override NpcObjectType NpcObjectType => NpcObjectType.Homing;
        public byte AttackCount { get => m_attackCount; set => m_attackCount = value; }
        #endregion
        public HomingObject(uint objectId, NpcTemplate template, SummonedController<ACreatureObject> controller, LocationTemplate spawnPoint, ACreatureObject creator, byte lvl, byte attackCount) : base(objectId, template, controller, spawnPoint, creator, lvl)
        {
            m_attackCount = attackCount;
        }
    }
}
