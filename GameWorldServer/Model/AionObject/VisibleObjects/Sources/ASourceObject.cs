using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Static;
using GameWorldServer.Model.World.Templates.Spawns;
using MathCore;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources
{
    public abstract class ASourceObject : AStaticObject
    {
        #region Variables
        protected LocationTemplate m_spawnPoint;
        #endregion
        #region Properties
        public Vector3F SpawnPoint => m_spawnPoint.PositionV;
        public LocationTemplate SpawnLocation => m_spawnPoint;
        public override short State => 1;
        #endregion
        protected ASourceObject(uint objectId, ASourceTemplate template, ASourceController controller, LocationTemplate spawnPoint) : base(objectId, template, controller)
        {
            m_spawnPoint = spawnPoint;
        }
    }
}
