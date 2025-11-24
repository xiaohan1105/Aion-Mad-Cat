using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Config.Model;
using GameWorldServer.Data;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Abyss;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.World.Level;
using GeoEngineCore;
using GeoEngineCore.Models;
using MathCore;
using MathCore.Bounding.Collison;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GameWorldServer.Model.World.Services
{
    [Startup(StartupType.World)]
    public sealed class WorldService : Singleton<WorldService>, IStartup
    {
        #region Variables
        Dictionary<int, WorldMap> m_worldMaps;
        ConcurrentDictionary<uint, VisibleObject> m_allObjects;
        ConcurrentDictionary<uint, PlayerObject> m_allPlayers;
        #endregion
        #region Properties
        public Dictionary<int, WorldMap> WorldMaps => m_worldMaps;
        public IEnumerable<PlayerObject> Players => m_allPlayers.Values;
        public IEnumerable<AbyssInfo> AbyssInfos => m_worldMaps.Values.SelectMany(m => m.AbyssInfos.Values);
        #endregion
        public void Initialize()
        {
            m_worldMaps = new Dictionary<int, WorldMap>();
            m_allObjects = new ConcurrentDictionary<uint, VisibleObject>();
            m_allPlayers = new ConcurrentDictionary<uint, PlayerObject>();

            //GeoMeshs geoMeshs = GeoMeshs.Initialize(@".\Data\Geo\meshs.geo");

            RegionHelper.Instance.RegionSize = 256;
            var time = DateTime.Now;
            float i = 0, full = DataManager.Instance.WorldIdTemplates.Count;
            int prec = 1;
            Console.Write("[");
            Console.CursorLeft += 100;
            Console.Write("]");
            Console.CursorLeft = 1;
            foreach (var template in DataManager.Instance.WorldIdTemplates.Values)
            {
                //m_worldMaps.Add(template.Id, new WorldMap(template, new WorldGeo(geoMeshs).LoadGeoMap(Path.Combine(Path.GetDirectoryName(geoMeshs.FilePath), template.Id + ".geo"))));
                if (!m_worldMaps.ContainsKey(template.Id))
                {
                    if (WorldConfig.Instance.CheckSurfaceZ)
                        m_worldMaps.Add(template.Id, new WorldMap(template, new TerrainWorldGeo().LoadGeoMap(Path.Combine(@".\Data\Geo\", template.Id + ".geo"))));
                    else
                        m_worldMaps.Add(template.Id, new WorldMap(template, new DummyWorldGeo()));
                }
                i++;
                if ((int)(i / full * 100f) > prec)
                {
                    Console.Write("■");
                    prec++;
                }
            }
            Console.WriteLine("■");
            Console.WriteLine($"Gen time: {DateTime.Now - time}");
            foreach (var map in m_worldMaps)
            {
                Log.Info($"Initialize World: {map.Key} {map.Value.WorldIdTemplate.Name}");
                map.Value.InitializeAbyss();
                map.Value.InitializeQuests();
                map.Value.GenerateChannels();
            }
        }
        public PlayerObject GetPlayer(uint playerId) => m_allPlayers.ContainsKey(playerId) ? m_allPlayers[playerId] : null;
        public PlayerObject GetPlayer(string name) => m_allPlayers.FirstOrDefault(p => p.Value.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Value ?? default;
        public void DoAllPlayer(Action<PlayerObject> playerAction)
        {
            foreach (var player in m_allPlayers)
            {
                playerAction?.Invoke(player.Value);
            }
        }
        public bool StoreObject(VisibleObject visibleObject)
        {
            if (m_allObjects.ContainsKey(visibleObject.ObjectId)) return false;

            m_allObjects.TryAdd(visibleObject.ObjectId, visibleObject);
            if (visibleObject is PlayerObject)
            {
                m_allPlayers.TryAdd(visibleObject.ObjectId, visibleObject as PlayerObject);
            }
            return true;
        }
        public void RemoveObject(VisibleObject visibleObject)
        {
            m_allObjects.TryRemove(visibleObject.ObjectId, out _);
            if (visibleObject is PlayerObject)
            {
                m_allPlayers.TryRemove(visibleObject.ObjectId, out _);
            }
        }
        public bool IsInWorld(VisibleObject @object) => m_allObjects.ContainsKey(@object.ObjectId);
        public WorldPosition CreatePosition(int worldId, Vector3F pos2, byte heading, uint instanceId = 0)
        {
            return new WorldPosition(m_worldMaps[worldId].LevelInstances[instanceId], pos2, heading);
        }
        public void Spawn(VisibleObject visibleObject)
        {
            if (visibleObject.WorldPosition.Spawned)
            {
                throw new Exception("Already Spawn");
            }

            visibleObject.Controller.OnBeforeSpawn();
            visibleObject.WorldPosition.Spawned = true;
            visibleObject.WorldPosition.LevelInstance.Add(visibleObject);
            visibleObject.Controller.OnAfterSpawn();
            visibleObject.NearbyList.DoUpdate();
        }
        public void Despawn(VisibleObject visibleObject)
        {
            visibleObject.WorldPosition.LevelInstance.Remove(visibleObject);
            visibleObject.WorldPosition.Spawned = false;
            visibleObject.NearbyList.ClearList();
        }
        public void SetPosition(VisibleObject visibleObject, int mapId, Vector3F pos, byte heading = 0, uint instanceId = 0)
        {
            if (visibleObject.WorldPosition?.Spawned ?? false)
            {
                Despawn(visibleObject);
            }
            visibleObject.WorldPosition = CreatePosition(mapId, pos, heading, instanceId);
        }
        public void UpdatePosition(VisibleObject visibleObject, Vector3F newPos, byte newHeading = 0, bool updateNearby = true)
        {
            if (!visibleObject.WorldPosition.Spawned)
                return;

            LevelRegion oldRegion = visibleObject.WorldPosition.LevelRegion;

            visibleObject.WorldPosition.UpdatePosition(newPos, newHeading);

            LevelRegion newRegion = visibleObject.WorldPosition.LevelRegion;

            if (newRegion != null)
            {
                if (oldRegion != newRegion)
                {
                    oldRegion.Remove(visibleObject);
                    newRegion.Add(visibleObject);
                }
                if (updateNearby)
                    visibleObject.NearbyList.DoUpdate();
            }
            if (visibleObject is PlayerObject)
                visibleObject.WorldPosition = visibleObject.WorldPosition;//Player pos UpdateRequired set
        }
        public float GetZ(VisibleObject visibleObject)
        {
            Vector3F pos = visibleObject.WorldPosition.Position;
            return visibleObject.WorldPosition.LevelInstance.WorldMapParent.WorldMapGeo.GetZ(pos.X, pos.Y, pos.Z, -1, visibleObject.WorldPosition.InstanceId);
        }
        public bool CanSee(VisibleObject visibleObject, VisibleObject targetObject)
        {
            float limit = GameMathHelper.GetDistance(visibleObject, targetObject);
            if (limit <= 0)
            {
                return true;
            }
            Vector3F pos = visibleObject.WorldPosition.Position;
            Vector3F toPos = targetObject.WorldPosition.Position;
            return visibleObject.WorldPosition.LevelInstance.WorldMapParent.WorldMapGeo.CanSee(pos.X, pos.Y, pos.Z, toPos.X, toPos.Y, toPos.Z, limit, true, false, visibleObject.WorldPosition.InstanceId);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject)
        {
            return Collisions(visibleObject, targetObject, 0f, true, CollisionIntention.All);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject, float limit)
        {
            return Collisions(visibleObject, targetObject, limit, true, CollisionIntention.All);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject, bool changeDirection)
        {
            return Collisions(visibleObject, targetObject, 0f, changeDirection, CollisionIntention.All);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject, float limit, bool changeDirection)
        {
            return Collisions(visibleObject, targetObject, limit, changeDirection, CollisionIntention.All);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject, params CollisionIntention[] collisions)
        {
            return Collisions(visibleObject, targetObject, 0f, true, false, collisions);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject, float limit, params CollisionIntention[] collisions)
        {
            return Collisions(visibleObject, targetObject, limit, true, false, collisions);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject, bool changeDirection, params CollisionIntention[] collisions)
        {
            return Collisions(visibleObject, targetObject, 0f, changeDirection, false, collisions);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject, float limit, bool changeDirection, params CollisionIntention[] collisions)
        {
            return Collisions(visibleObject, targetObject, limit, changeDirection, false, collisions);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, VisibleObject targetObject, float limit, bool changeDirection, bool fly, params CollisionIntention[] collisions)
        {
            return Collisions(visibleObject.WorldPosition.WorldId, visibleObject.WorldPosition.Position, targetObject.WorldPosition.Position, limit, visibleObject.WorldPosition.InstanceId, changeDirection, fly, collisions);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, Vector3F toPosition, float limit, bool changeDirection, bool fly, params CollisionIntention[] collisions)
        {
            return Collisions(visibleObject.WorldPosition.WorldId, visibleObject.WorldPosition.Position, toPosition, limit, visibleObject.WorldPosition.InstanceId, changeDirection, fly, collisions);
        }
        public CollisionResults Collisions(VisibleObject visibleObject, Vector3F toPosition, bool changeDirection, params CollisionIntention[] collisions)
        {
            return Collisions(visibleObject.WorldPosition.WorldId, visibleObject.WorldPosition.Position, toPosition, 0, visibleObject.WorldPosition.InstanceId, changeDirection, false, collisions);
        }
        public CollisionResults Collisions(int worldId, Vector3F position, Vector3F toPosition, float limit, uint instanceId, bool changeDirection, bool fly, params CollisionIntention[] collisions)
        {
            return Collisions(worldId, position.X, position.Y, position.Z, toPosition.X, toPosition.Y, toPosition.Z, limit, instanceId, changeDirection, fly, collisions);
        }
        public CollisionResults Collisions(int worldId, float x, float y, float z, float toX, float toY, float toZ, float limit, uint instanceId, bool changeDirection, bool fly, params CollisionIntention[] collisions)
        {
            return m_worldMaps[worldId].WorldMapGeo.Collisions(x, y, z, toX, toY, toZ, limit, changeDirection, fly, instanceId, collisions);
        }
    }
}
