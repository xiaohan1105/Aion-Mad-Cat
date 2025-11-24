using Common.Models.Primitives;
using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Level.Enums;
using GameWorldServer.Model.World.Zone;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace GameWorldServer.World.Level
{
    public class LevelRegion
    {
        #region Variables
        protected int m_regionId;
        protected AtomicBoolean m_active;
        protected AtomicInteger m_playerCount;
        protected LevelInstance m_parent;
        protected IEnumerable<ZoneInstance> m_zones;
        protected ConcurrentDictionary<uint, VisibleObject> m_objects;
        protected LevelRegion[] m_neighbourRegions;
        protected SimpleTask m_wakeUpTask;
        protected SimpleTask m_lieDownTask;
        #endregion
        #region Properties
        public int RegionId => m_regionId;
        public bool IsActive => m_active.Value;
        //public bool ContainsNeighbour(int regionId) => m_neighbourRegions.ContainsKey(regionId);
        //public LevelRegion GetNeighbourRegion(int regionId) => m_neighbourRegions[regionId];
        public LevelInstance Parent => m_parent;
        public LevelType LevelType => Parent.LevelType;
        public LevelRegion[] NeighbourRegions => m_neighbourRegions;
        public ConcurrentDictionary<uint, VisibleObject> Objects => m_objects;
        #endregion
        public LevelRegion(int regionId, LevelInstance parent, IEnumerable<ZoneInstance> zones)
        {
            m_regionId = regionId;
            m_active = new AtomicBoolean(false);
            m_playerCount = new AtomicInteger(0);
            m_parent = parent;
            m_zones = zones;
            m_objects = new ConcurrentDictionary<uint, VisibleObject>();
            m_neighbourRegions = new LevelRegion[] { this };
        }
        public void AddNeighbourRegion(LevelRegion neighbour)
        {
            Array.Resize(ref m_neighbourRegions, m_neighbourRegions.Length + 1);
            m_neighbourRegions[m_neighbourRegions.Length - 1] = neighbour;
        }
        public void Add(VisibleObject visibleObject)
        {
            if (m_objects.TryAdd(visibleObject.ObjectId, visibleObject) && visibleObject is PlayerObject)
            {
                CheckActiveness(m_playerCount.IncrementAndGet() > 0);
            }
        }
        public void Remove(VisibleObject visibleObject)
        {
            if (m_objects.TryRemove(visibleObject.ObjectId, out _) && visibleObject is PlayerObject)
            {
                CheckActiveness(m_playerCount.DecrementAndGet() <= 0);
            }
        }
        protected void CheckActiveness(bool active)
        {
            if (active && m_active.FalseToTrue())
                WakeUpNeighbours();
            else if (!active)
                LieDownNeighbours();
        }
        private void WakeUpNeighbours()
        {
            m_lieDownTask?.Deactivate();

            m_wakeUpTask?.Deactivate();
            m_wakeUpTask = ThreadPoolManager.Schedule($"Region wake up {m_regionId}", () =>
            {
                WakeUpObjects();
                foreach (var neighbour in m_neighbourRegions)
                {
                    neighbour.WakeUp();
                }
            }, 1000);
        }
        private void LieDownNeighbours()
        {
            m_wakeUpTask?.Deactivate();

            m_lieDownTask?.Deactivate();
            m_lieDownTask = ThreadPoolManager.Schedule($"Region lie down {m_regionId}", () =>
            {
                foreach (var neighbour in m_neighbourRegions)
                {
                    if (!neighbour.HasActiveNeighbour())
                        neighbour.LieDown();
                }
            }, 60000);
        }
        protected void WakeUp()
        {
            if (m_active.FalseToTrue())
            {
                WakeUpObjects();
            }
        }
        protected void LieDown()
        {
            if (m_active.TrueToFalse())
            {
                LieDownObjects();
            }
        }
        protected void WakeUpObjects()
        {
            Log.Debug($"Activating in map {m_parent.WorldMapParent.WorldId} region {m_regionId}");
            foreach (var visibleObject in m_objects)
            {
                if (visibleObject.Value is ACreatureObject)
                {
                    AiWakeUpService.OnEnterWakeUp((visibleObject.Value as ACreatureObject).CreatureController.CreatureAi);
                }
            }
        }
        protected bool HasActiveNeighbour()
        {
            foreach (var neighbour in m_neighbourRegions)
            {
                if (neighbour != null && neighbour.IsActive && neighbour.m_playerCount.Value > 0)
                    return true;
            }
            return false;
        }
        protected void LieDownObjects()
        {
            Log.Debug($"Deactivating in map {m_parent.WorldMapParent.WorldId} region {m_regionId}");
            foreach (var visibleObject in m_objects)
            {
                if (visibleObject.Value is ACreatureObject)
                {
                    AiWakeUpService.OnLeaveWakeUp((visibleObject.Value as ACreatureObject).CreatureController.CreatureAi);
                }
            }
        }
        public void Destroy()
        {
            m_objects.Clear();
            Array.Clear(m_neighbourRegions, 0, m_neighbourRegions.Length);
        }

        public override string ToString()
        {
            return $"Id: {RegionId} Object count: {m_objects.Count}";
        }

        public override bool Equals(object obj)
        {
            return obj is LevelRegion region && m_regionId == region.m_regionId && m_parent.WorldMapParent.WorldId == region.m_parent.WorldMapParent.WorldId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(m_regionId);
        }
    }
}
