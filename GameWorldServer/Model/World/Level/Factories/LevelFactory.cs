using GameWorldServer.Model.AionObject;
using GameWorldServer.Model.World;
using GameWorldServer.World.Level;

namespace GameWorldServer.Model.World.Level.Factories
{
    public class LevelFactory
    {
        public static LevelInstance CreateLevel(WorldMap parent, uint instanceId, AAionObject ownerId = null)
        {
            return new LevelInstance(parent, instanceId, ownerId);
        }
    }
}
