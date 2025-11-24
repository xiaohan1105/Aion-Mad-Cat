using GameWorldServer.Model.Ai.Npc;
using System.Collections.Concurrent;

namespace GameWorldServer.Tasks.Manager
{
    public sealed class AiTaskManager : APeriodicTaskManager
    {
        static AiTaskManager m_instance = null;
        static readonly object m_padlock = new object();
        public static AiTaskManager Instance
        {
            get
            {
                lock (m_padlock)
                {
                    if (m_instance == null)
                    {
                        m_instance = new AiTaskManager();
                    }
                    return m_instance;
                }
            }
        }

        readonly ConcurrentDictionary<uint, ANpcAi> m_npcAis;

        public AiTaskManager() : base(100)
        {
            m_npcAis = new ConcurrentDictionary<uint, ANpcAi>();
        }

        public void Add(ANpcAi npcAi)
        {
            m_npcAis.TryAdd(npcAi.Owner.ObjectId, npcAi);
        }
        public void Remove(ANpcAi npcAi)
        {
            m_npcAis.TryRemove(npcAi.Owner.ObjectId, out _);
        }
        public override void Run()
        {
            foreach (var item in m_npcAis)
            {
                item.Value.DoNextAction();
            }
        }
    }
}
