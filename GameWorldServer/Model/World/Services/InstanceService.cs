using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Model.World.Level.Factories;
using GameWorldServer.World.Level;
using System;
using System.Collections.Concurrent;

namespace GameWorldServer.Model.World.Services
{
    [Startup(StartupType.World)]
    public sealed class InstanceService : Singleton<InstanceService>, IStartup
    {
        public static readonly int DestroyDelay = 10;//mins

        #region Variables
        private ConcurrentDictionary<uint, LevelInstance> m_instances;
        #endregion
        public void Initialize()
        {
            m_instances = new ConcurrentDictionary<uint, LevelInstance>();
            ThreadPoolManager.Schedule("InstanceDestroyChecker", () => InstanceChecker(), 150000, 60000);
        }
        public LevelInstance GetNextInstance(int worldId, uint ownerId)
        {
            if (!WorldService.Instance.WorldMaps.ContainsKey(worldId)) return null;
            var worldMap = WorldService.Instance.WorldMaps[worldId];

            if (!worldMap.WorldIdTemplate.IsInstance) return null;

            LevelInstance insta = LevelFactory.CreateLevel(worldMap, worldMap.NextInstanceId);

            SpawnService.SpawnLevelInstance(insta);

            insta.UpdateDestroyTime();

            m_instances.TryAdd(insta.Id, insta);

            return insta;
        }
        private void InstanceChecker()
        {
            foreach (var insta in m_instances)
            {
                if (insta.Value.Players.Count > 0)
                {
                    insta.Value.UpdateDestroyTime();
                    continue;
                }
                if (DateTime.Now > insta.Value.InstanceDestroyTime)
                {
                    DestroyInstance(insta.Value.Id);
                    continue;
                }
            }
        }

        public void DestroyInstance(uint instanceId)
        {
            LevelInstance instance;
            m_instances.TryRemove(instanceId, out instance);
            instance?.Destroy();//TODO
        }
    }
}
