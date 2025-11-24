using GameWorldServer.Model.AionObject.VisibleObjects.Static.Door.Controllers;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Static.Door
{
    public class DoorObject : AStaticObject
    {
        #region Properties
        public DoorController DoorController => m_controller as DoorController;
        public ObjectSpawnInfo ObjectSpawnInfo => m_template as ObjectSpawnInfo;
        public override int EditorId => ObjectSpawnInfo.EditorId;
        public override short State => (short)DoorController.State;
        #endregion
        public DoorObject(uint objectId, ObjectSpawnInfo spawnInfo) : base(objectId, spawnInfo, new DoorController())
        {
        }
    }
}
