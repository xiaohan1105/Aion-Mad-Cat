using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources
{
    public class GatherObject : ASourceObject
    {
        #region Properties
        public GatherController GatherController => Controller as GatherController;
        public GatherSrcTemplate GatherTemplate => Template as GatherSrcTemplate;
        public override int EditorId => SpawnLocation.EditorId;
        #endregion
        public GatherObject(uint objectId, GatherSrcTemplate template, LocationTemplate spawnPoint) : base(objectId, template, new GatherController(new PlayerAwareNearbyList()), spawnPoint)
        {
        }
    }
}
