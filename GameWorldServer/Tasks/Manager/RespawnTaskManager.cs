using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.World.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GameWorldServer.Tasks.Manager
{
    public sealed class RespawnTaskManager : APeriodicTaskManager
    {
        static RespawnTaskManager m_instance = null;
        static readonly object m_padlock = new object();

        public static RespawnTaskManager Instance
        {
            get
            {
                lock (m_padlock)
                {
                    if (m_instance == null)
                    {
                        m_instance = new RespawnTaskManager();
                    }
                    return m_instance;
                }
            }
        }

        readonly ConcurrentDictionary<uint, NpcObject> m_respawnNpcs;
        readonly RespawnManager m_respawnManager;

        public RespawnTaskManager() : base(100)
        {
            m_respawnNpcs = new ConcurrentDictionary<uint, NpcObject>();
            m_respawnManager = new RespawnManager();
        }

        public void Add(NpcObject npc)
        {
            m_respawnNpcs.TryAdd(npc.ObjectId, npc);
        }
        public void Remove(NpcObject npc)
        {
            m_respawnNpcs.TryRemove(npc.ObjectId, out _);
        }
        public override void Run()
        {
            List<NpcObject> respawnNpcs = new List<NpcObject>();
            foreach (var item in m_respawnNpcs)
            {
                if (item.Value.RespawnDate <= DateTime.Now)
                {
                    respawnNpcs.Add(item.Value);
                }
            }
            m_respawnManager.Execute(respawnNpcs);
        }
    }

    class RespawnManager : AFIFOExecutableQueue<NpcObject>
    {
        protected override void ExecuteFirst(NpcObject npc)
        {
            SpawnService.RespawnNpc(npc);
        }
    }
}
