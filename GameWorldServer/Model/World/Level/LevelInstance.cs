using AiCore.Templates.Enums;
using Common.Utilities;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Abyss;
using GameWorldServer.Model.AionObject;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Static.Door;
using GameWorldServer.Model.World;
using GameWorldServer.Model.World.Level.Enums;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Model.World.Templates.Spawns;
using GameWorldServer.Model.World.Zone;
using GameWorldServer.Tasks.Manager;
using MathCore;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.World.Level
{
    public class LevelInstance
    {
        #region Variables
        protected ConcurrentDictionary<int, LevelRegion> m_regions;
        protected ConcurrentDictionary<uint, PlayerObject> m_players;
        protected ConcurrentDictionary<uint, VisibleObject> m_objects;
        protected ConcurrentDictionary<int, DoorObject> m_doors;
        protected ConcurrentDictionary<string, SpawnConditionValue> m_spawnConditions;
        protected DateTime m_instanceDestroyTime;
        protected byte[] m_worldFlagVars;
        #endregion
        #region Propeties
        public readonly WorldMap WorldMapParent;
        public readonly uint Id;
        public int WorldId => WorldMapParent.WorldId;
        public LevelType LevelType => WorldMapParent.WorldIdTemplate.LevelType;
        public ConcurrentDictionary<uint, PlayerObject> Players => m_players;
        public ConcurrentDictionary<uint, VisibleObject> Objects => m_objects;
        public ConcurrentDictionary<int, DoorObject> Doors => m_doors;
        public IEnumerable<KeyValuePair<string, SpawnConditionValue>> SpawnConditionVariables => m_spawnConditions;
        public Dictionary<int, AbyssInfo> AbyssInfos => WorldMapParent.AbyssInfos;
        #endregion
        public DateTime InstanceDestroyTime => m_instanceDestroyTime;
        public AAionObject Owner { get; protected set; }
        public LevelInstance(WorldMap parent, uint instanceId, AAionObject owner)
        {
            WorldMapParent = parent;
            Id = instanceId;
            WorldMapParent.LevelInstances.TryAdd(Id, this);
            m_regions = new ConcurrentDictionary<int, LevelRegion>();
            m_players = new ConcurrentDictionary<uint, PlayerObject>();
            m_objects = new ConcurrentDictionary<uint, VisibleObject>();
            m_doors = new ConcurrentDictionary<int, DoorObject>();
            m_spawnConditions = new ConcurrentDictionary<string, SpawnConditionValue>();
            Owner = owner;
            InitializeSpawnConditionValues();
            switch (LevelType)   
            {
                case LevelType.Dimension2:
                    Create2DRegions();
                    break;
                case LevelType.Dimension3:
                    Create3DRegions();
                    break;
                default:
                    break;
            }
        }
        public bool IsRegistration(PlayerObject player) => Players.ContainsKey(player.ObjectId);
        void InitializeSpawnConditionValues()
        {
            if (WorldMapParent.WorldTemplate != null)
            {
                foreach (var territory in WorldMapParent.WorldTemplate.NpcSpawns.Territories)
                {
                    if (territory.ConditionInfos != null)
                    {
                        foreach (var info in territory.ConditionInfos.Infos)
                        {
                            foreach (var name in info.ConditionParam.VariableNames)
                            {
                                if (!m_spawnConditions.ContainsKey(name))
                                    m_spawnConditions.TryAdd(name, new SpawnConditionValue(info.ConditionParam, territory, name, 0));
                            }
                        }
                    }
                }
            }
        }
        void Create2DRegions()
        {
            int RegionSize = RegionHelper.Instance.RegionSize;
            int size = WorldMapParent.WorldSize;
            int regionId;
            // Create all mapRegion
            for (int x = 0; x < size; x = x + RegionSize)
            {
                for (int y = 0; y < size; y = y + RegionSize)
                {
                    regionId = RegionHelper.Instance.Get2DRegionId(x, y);
                    m_regions[regionId] = CreateLevelRegion(regionId);
                }
            }
            // Add Neighbour
            for (int x = 0; x < size; x = x + RegionSize)
            {
                for (int y = 0; y < size; y = y + RegionSize)
                {
                    LevelRegion levelRegion = m_regions[RegionHelper.Instance.Get2DRegionId(x, y)];
                    for (int x2 = x - RegionSize; x2 <= x + RegionSize; x2 += RegionSize)
                    {
                        for (int y2 = y - RegionSize; y2 <= y + RegionSize; y2 += RegionSize)
                        {
                            if (x2 == x && y2 == y)
                            {
                                continue;
                            }
                            int neighbourId = RegionHelper.Instance.Get2DRegionId(x2, y2);
                            if (m_regions.ContainsKey(neighbourId))
                            {
                                levelRegion.AddNeighbourRegion(m_regions[neighbourId]);
                            }
                        }
                    }
                }
            }
        }
        void Create3DRegions()
        {
            int RegionSize = RegionHelper.Instance.RegionSize;
            int size = WorldMapParent.WorldSize;
            float maxZ = (float)Math.Round((float)size / RegionSize) * RegionSize;
            int regionId;
            // Create all mapRegion
            for (int x = 0; x < size; x = x + RegionSize)
            {
                for (int y = 0; y < size; y = y + RegionSize)
                {
                    for (int z = 0; z < maxZ; z = z + RegionSize)
                    {
                        regionId = RegionHelper.Instance.Get3DRegionId(x, y, z);
                        m_regions[regionId] = CreateLevelRegion(regionId);
                    }
                }
            }
            // Add Neighbour
            for (int x = 0; x < size; x = x + RegionSize)
            {
                for (int y = 0; y < size; y = y + RegionSize)
                {
                    for (int z = 0; z < maxZ; z = z + RegionSize)
                    {
                        LevelRegion levelRegion = m_regions[RegionHelper.Instance.Get3DRegionId(x, y, z)];
                        for (int x2 = x - RegionSize; x2 <= x + RegionSize; x2 += RegionSize)
                        {
                            for (int y2 = y - RegionSize; y2 <= y + RegionSize; y2 += RegionSize)
                            {
                                for (int z2 = z - RegionSize; z2 < z + RegionSize; z2 += RegionSize)
                                {
                                    if (x2 == x && y2 == y && z2 == z)
                                    {
                                        continue;
                                    }
                                    int neighbourId = RegionHelper.Instance.Get3DRegionId(x2, y2, z2);
                                    if (m_regions.ContainsKey(neighbourId))
                                    {
                                        levelRegion.AddNeighbourRegion(m_regions[neighbourId]);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        LevelRegion CreateLevelRegion(int regionId)
        {
            float startX = RegionHelper.Instance.GetXFrom2DRegionId(regionId);
            float startY = RegionHelper.Instance.GetYFrom2DRegionId(regionId);
            int size = WorldMapParent.WorldSize;
            float maxZ = (float)Math.Round((float)size / RegionHelper.Instance.RegionSize) * RegionHelper.Instance.RegionSize;
            IEnumerable<ZoneInstance> zones = FilterZones(WorldMapParent.WorldId, regionId, startX, startY, 0, maxZ);
            return new LevelRegion(regionId, this, zones);
        }
        IEnumerable<ZoneInstance> FilterZones(int worldId, int regionId, float startX, float startY, float minZ, float maxZ)
        {
            List<ZoneInstance> regionZones = new List<ZoneInstance>();
            //foreach (var zone in Parent.SubZones.Zones)
            //{
            //    if(zone.PointsInfo.ZonaIsInside(startX, startY, startX + RegionSize, startY + RegionSize))
            //    {
            //        regionZones.Add(new ZoneInstance(zone));
            //    }
            //}
            //foreach (var limit in Parent.LimitAreas.Limits)
            //{
            //    if (limit.PointsInfo.ZonaIsInside(startX, startY, startX + RegionSize, startY + RegionSize))
            //    {
            //        regionZones.Add(new ZoneInstance(limit));
            //    }
            //}
            return regionZones;
        }
        public LevelRegion GetRegion(Vector3F pos)
        {
            return GetRegion(pos.X, pos.Y, pos.Z);
        }
        public LevelRegion GetRegion(float x, float y, float z)
        {
            if(LevelType == LevelType.Dimension2)
            {
                return m_regions[RegionHelper.Instance.Get2DRegionId(x, y)];
            }
            else
            {
                return m_regions[RegionHelper.Instance.Get3DRegionId(x, y, z)];
            }
        }
        public void OnLeaveLevel(VisibleObject visibleObject)
        {

        }
        public void OnEnterLevel(VisibleObject visibleObject)
        {
            
        }
        public void Add(VisibleObject visibleObject)
        {
            if (visibleObject is PlayerObject)
            {
                m_players.TryAdd(visibleObject.ObjectId, visibleObject as PlayerObject);
            }
            else if (visibleObject is DoorObject)
            {
                m_doors.TryAdd(((DoorObject)visibleObject).ObjectSpawnInfo.Id, visibleObject as DoorObject);
            }
            else
            {
                m_objects.TryAdd(visibleObject.ObjectId, visibleObject);
            }
            visibleObject.WorldPosition.LevelRegion.Add(visibleObject);
        }
        public void Remove(VisibleObject visibleObject)
        {
            if (visibleObject is PlayerObject)
            {
                m_players.TryRemove(visibleObject.ObjectId, out _);
            }
            else if (visibleObject is DoorObject)
            {
                m_doors.TryRemove(((DoorObject)visibleObject).ObjectSpawnInfo.Id, out _);
            }
            else
            {
                m_objects.TryRemove(visibleObject.ObjectId, out _);
            }
            visibleObject.WorldPosition.LevelRegion.Remove(visibleObject);
        }
        public VisibleObject GetObject(uint objectId) => m_objects.ContainsKey(objectId) ? m_objects[objectId] : null;
        public IEnumerable<VisibleObject> GetObjects(string name) => m_objects.Where(o => o.Value.Name == name).Select(k => k.Value);
        public IEnumerable<VisibleObject> GetObjects(int modelId) => m_objects.Where(o => o.Value.ModelId == modelId).Select(k => k.Value);
        public bool GetWorldFlagVar(FlagvarIndicator indicator)
        {
            return (m_worldFlagVars[(int)indicator / 6] >> ((int)indicator % 6) & 0x01) == 1;
        }
        public bool SetWorldFlagVar(FlagvarIndicator indicator, bool value)
        {
            bool oldValue = GetWorldFlagVar(indicator);
            if (value)
            {
                m_worldFlagVars[(int)indicator / 6] |= (byte)(0x01 << ((int)indicator % 6));
            }
            else
            {
                m_worldFlagVars[(int)indicator / 6] &= (byte)~(0x01 << ((int)indicator % 6));
            }
            return oldValue != GetWorldFlagVar(indicator);
        }
        public bool ContainsSpawnConditionVariable(string name) => m_spawnConditions.ContainsKey(name);
        public int GetSpawnConditionVariable(string name) => m_spawnConditions[name].Value;
        public bool ChangeSpawnConditionVariable(string name, int value)
        {
            var spawnCondi = m_spawnConditions[name];
            spawnCondi.Value = value;
            SpawnService.Instance.CheckTerritoryConditions(spawnCondi.TerritorySpawn);
            return false;
        }
        public void DoAllPlayer(Action<PlayerObject> action)
        {
            foreach (var item in m_players)
            {
                action?.Invoke(item.Value);
            }
        }
        public void UpdateDestroyTime()
        {
            m_instanceDestroyTime = DateTime.Now.AddMinutes(InstanceService.DestroyDelay);
        }
        public void Destroy()
        {
            Log.Debug($"Destroy objects");
            foreach (var @object in Objects.Values)
            {
                WorldService.Instance.Despawn(@object);
            }
            foreach (var @object in Objects.Values)
            {
                if (@object is NpcObject)
                    RespawnTaskManager.Instance.Remove(@object as NpcObject);
            }
            Objects.Clear();
            Log.Debug($"Destroy regions");
            foreach (var region in m_regions.Values)
            {
                region.Destroy();
            }
            m_regions.Clear();
            WorldService.Instance.WorldMaps[WorldMapParent.WorldId].LevelInstances.TryRemove(Id, out _);
        }

        public override bool Equals(object obj)
        {
            return obj is LevelInstance instance &&
                   Id == instance.Id &&
                   WorldId == instance.WorldId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, WorldId);
        }
    }
}
