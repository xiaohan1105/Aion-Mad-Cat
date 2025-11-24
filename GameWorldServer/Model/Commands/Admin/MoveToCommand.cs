using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.World;
using GameWorldServer.Model.World.Level.Factories;
using GameWorldServer.Model.World.Services;
using MathCore;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "moveto")]
    public sealed class MoveToCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            int worldId = int.Parse(parameters[0]);
            float x = uint.Parse(parameters[1]);
            float y = uint.Parse(parameters[2]);
            float z = uint.Parse(parameters[3]);
            GoTo(admin, worldId, x, y, z);
        }
        static void GoTo(PlayerObject admin, int worldId, float x, float y, float z, int h = -1)
        {
            if (h == -1) h = admin.WorldPosition.Heading;
            WorldMap nameMap = WorldService.Instance.WorldMaps[worldId];
            Vector3F coordinate = new Vector3F(x, y, z);
            if (nameMap.WorldIdTemplate.IsInstance)
            {
                TeleportService.TeleportTo(admin, nameMap.WorldId, coordinate, h, GetInstanceId(admin, nameMap.WorldId));
            }
            else
            {
                TeleportService.TeleportTo(admin, nameMap.WorldId, coordinate, admin.WorldPosition.Heading);
            }
        }
        static uint GetInstanceId(PlayerObject admin, int worldId)
        {
            uint instanceId = 0;
            var worldMap = WorldService.Instance.WorldMaps[worldId];
            if (admin.WorldPosition.WorldId == worldId)
            {
                foreach (var instance in worldMap.LevelInstances.Values)
                {
                    if (instance.IsRegistration(admin))
                    {
                        return instance.Id;
                    }
                }
            }
            instanceId = worldMap.NextInstanceId;
            LevelFactory.CreateLevel(worldMap, instanceId, admin);
            return instanceId;
        }
    }
}
