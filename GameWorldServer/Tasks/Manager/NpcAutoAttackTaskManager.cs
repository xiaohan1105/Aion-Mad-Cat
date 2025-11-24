using Common.Utilities;
using GameWorldServer.Model.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using System.Collections.Concurrent;

namespace GameWorldServer.Tasks.Manager
{
    public sealed class NpcAutoAttackTaskManager : APeriodicTaskManager
    {
        static NpcAutoAttackTaskManager _instance = null;
        static readonly object _padlock = new object();
        public static NpcAutoAttackTaskManager Instance
        {
            get
            {
                lock (_padlock)
                {
                    if (_instance == null)
                    {
                        _instance = new NpcAutoAttackTaskManager();
                    }
                    return _instance;
                }
            }
        }
        readonly ConcurrentDictionary<uint, NpcObject> m_attackingNpcs;
        public NpcAutoAttackTaskManager() : base(100)
        {
            m_attackingNpcs = new ConcurrentDictionary<uint, NpcObject>();
        }
        public void Add(NpcObject npc)
        {
            m_attackingNpcs.TryAdd(npc.ObjectId, npc);
        }
        public void Remove(NpcObject npc)
        {
            m_attackingNpcs.TryRemove(npc.ObjectId, out _);
        }
        public override void Run()
        {
            NpcObject npc;
            foreach (var item in m_attackingNpcs)
            {
                npc = item.Value;
                if (npc.NpcAttackController.IsNextAttackScheduled)
                {
                    AiAttackService.AttackAction(npc.NpcController.NpcAi);
                }
            }
        }
    }
}
