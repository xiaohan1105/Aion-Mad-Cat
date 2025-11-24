using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Expirable;
using System;
using System.Collections.Concurrent;

namespace GameWorldServer.Tasks.Manager
{
    public class ExpirableTaskManager : APeriodicTaskManager
    {
        static ExpirableTaskManager m_instance = null;
        static readonly object m_padlock = new object();
        public static ExpirableTaskManager Instance
        {
            get
            {
                lock (m_padlock)
                {
                    if (m_instance == null)
                    {
                        m_instance = new ExpirableTaskManager();
                    }
                    return m_instance;
                }
            }
        }

        readonly ConcurrentDictionary<IExpirable, PlayerObject> m_expirables;

        public ExpirableTaskManager() : base(1000)//1 mins for development
        {
            m_expirables = new ConcurrentDictionary<IExpirable, PlayerObject>();
        }

        public void Add(IExpirable expirable, PlayerObject player)
        {
            if (m_expirables.ContainsKey(expirable)) return;
            m_expirables.TryAdd(expirable, player);
        }
        public void Remove(IExpirable expirable)
        {
            m_expirables.TryRemove(expirable, out _);
        }
        public override void Run()
        {
            foreach (var expirable in m_expirables)
            {
                if (expirable.Key.ExpireTime <= DateTime.Now && expirable.Key.CanExpireNow)
                {
                    expirable.Key.ExpireEnd(expirable.Value);
                    Remove(expirable.Key);
                }
            }
        }
    }
}
