using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.World.Level;
using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers
{
    public class VisibleNearbyList
    {
        #region Variables
        protected VisibleObject m_owner;
        protected ConcurrentDictionary<uint, VisibleObject> m_knowObjects;
        protected ConcurrentDictionary<uint, PlayerObject> m_players;
        #endregion
        protected virtual bool IsAwareOf(VisibleObject visibleObject) => true;

        public VisibleNearbyList()
        {
            m_knowObjects = new ConcurrentDictionary<uint, VisibleObject>();
            m_players = new ConcurrentDictionary<uint, PlayerObject>();
        }
        internal virtual void SetOwner([AllowNull] VisibleObject visibleObject)
        {
            if (m_owner == null) m_owner = visibleObject;
        }
        public VisibleObject this[uint objectId] => m_knowObjects[objectId];
        public bool Contains(uint objectId) => m_knowObjects.ContainsKey(objectId);
        public virtual bool Add(VisibleObject visibleObject)
        {
            if (!IsAwareOf(visibleObject) || visibleObject == m_owner || Contains(visibleObject.ObjectId))
                return false;

            bool result = m_knowObjects.TryAdd(visibleObject.ObjectId, visibleObject);
            if (result)
            {
                m_owner.Controller.OnSeeObject(visibleObject);
                if (visibleObject is PlayerObject) m_players.TryAdd(visibleObject.ObjectId, visibleObject as PlayerObject);
            }
            return result;
        }
        public virtual bool Remove(uint objectId)
        {
            VisibleObject visibleObject;
            bool result = m_knowObjects.TryRemove(objectId, out visibleObject);

            if (result)
            {
                m_owner.Controller.OnLostSeeObject(visibleObject);
                if (visibleObject is PlayerObject) m_players.TryRemove(objectId, out _);
            }
            return result;
        }
        public virtual void DoUpdate()
        {
            ForgetObjects();
            FindVisibleObjects();
        }
        public void ClearList()
        {
            foreach (var visibleObject in m_knowObjects)
            {
                visibleObject.Value.NearbyList.Remove(m_owner.ObjectId);
            }
            m_knowObjects.Clear();
            m_players.Clear();
        }
        #region DoOnAll methods
        public int DoOnAllObjects(Action<VisibleObject> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var @object in m_knowObjects)
            {
                if (@object.Value == m_owner) continue;
                action?.Invoke(@object.Value);
                if (++count >= limit) return count;
            }
            return count;
        }
        public int DoOnAllObjects(Func<VisibleObject, bool> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var @object in m_knowObjects)
            {
                if (@object.Value == m_owner) continue;
                if (!action?.Invoke(@object.Value) ?? true) return count;
                if (++count >= limit) return count;
            }
            return count;
        }
        public int DoOnAllCreatures(Action<ACreatureObject> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var @object in m_knowObjects)
            {
                if (@object.Value is ACreatureObject creature && creature != m_owner)
                {
                    action?.Invoke(creature);
                    if (++count >= limit) return count;
                }
            }
            return count;
        }
        public int DoOnAllCreatures(Func<ACreatureObject, bool> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var @object in m_knowObjects)
            {
                if (@object.Value is ACreatureObject creature && creature != m_owner)
                {
                    if (!(action?.Invoke(creature) ?? true)) return count;
                    if (++count >= limit) return count;
                }
            }
            return count;
        }
        public int DoOnAllPlayers(Action<PlayerObject> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var player in m_players)
            {
                action?.Invoke(player.Value);
                if (++count >= limit) return count;
            }
            return count;
        }
        public int DoOnAllPlayers(Func<PlayerObject, bool> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var player in m_players)
            {
                if (!action?.Invoke(player.Value) ?? true) return count;
                if (++count >= limit) return count;
            }
            return count;
        }
        public int DoOnAllNpcs(Action<NpcObject> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var @object in m_knowObjects)
            {
                if (@object.Value is NpcObject npc && npc != m_owner)
                {
                    action?.Invoke(npc);
                    if (++count >= limit) return count;
                }
            }
            return count;
        }
        public int DoOnAllNpcs(Func<NpcObject, bool> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var @object in m_knowObjects)
            {
                if (@object.Value is NpcObject npc && npc != m_owner)
                {
                    if (!action?.Invoke(npc) ?? true) return count;
                    if (++count >= limit) return count;
                }
            }
            return count;
        }
        public int DoOnAllNpcs(Func<NpcObject, VisibleObject, bool> action, int limit = int.MaxValue)
        {
            int count = 0;
            foreach (var @object in m_knowObjects)
            {
                if (@object.Value is NpcObject npc && npc != m_owner)
                {
                    if (!action?.Invoke(npc, m_owner) ?? true) return count;
                    if (++count >= limit) return count;
                }
            }
            return count;
        }
        #endregion
        void ForgetObjects()
        {
            foreach (var visibleObject in m_knowObjects)
            {
                if (!CheckObjectInRange(visibleObject.Value))
                {
                    if (Remove(visibleObject.Key))
                        visibleObject.Value.NearbyList.Remove(m_owner.ObjectId);
                }
            }
        }
        void FindVisibleObjects()
        {
            if (m_owner.WorldPosition?.Spawned ?? false)
            {
                LevelRegion[] regions = m_owner.WorldPosition.LevelRegion?.NeighbourRegions ?? null;
                if (regions != null)
                {
                    foreach (var region in regions)
                    {
                        foreach (var visibleObject in region.Objects)
                        {
                            if (visibleObject.Value == null) continue;
                            if (!visibleObject.Value.WorldPosition.Spawned) continue;
                            if (!IsAwareOf(visibleObject.Value)) continue;
                            if (visibleObject.Value == m_owner) continue;
                            if (Contains(visibleObject.Value.ObjectId)) continue;
                            if (!CheckObjectInRange(visibleObject.Value)) continue;

                            if (Add(visibleObject.Value))
                                visibleObject.Value.NearbyList.Add(m_owner);
                        }
                    }
                }
            }
        }
        bool CheckObjectInRange(VisibleObject newObject)
        {
            // check if Z distance is greater than maxZvisibleDistance
            if (Math.Abs(m_owner.WorldPosition.Z - newObject.WorldPosition.Z) > VisibleObject.MaxZvisibleDistance)
            {
                return false;
            }

            return GameMathHelper.IsInRange(m_owner, newObject, VisibleObject.VisibilityDistance);
        }
    }
}
