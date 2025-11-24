using GameWorldServer.Factories;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Static.Door.Factories
{
    public class DoorFactory
    {
        public static DoorObject CreateDoor(ObjectSpawnInfo spawnInfo)
        {
            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = spawnInfo.Pos_X,
                    Y = spawnInfo.Pos_Y,
                    Z = spawnInfo.Pos_Z
                },
                EditorId = spawnInfo.EditorId,
                WayPointNames = new string[] { }
            };
            point.PostDeserialize();

            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);

            DoorObject newDoor = new DoorObject(objectId, spawnInfo);

            newDoor?.Controller.SetOwner(newDoor);

            return newDoor;
        }
    }
}
