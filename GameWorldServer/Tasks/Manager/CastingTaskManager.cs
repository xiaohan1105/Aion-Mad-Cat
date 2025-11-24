using GameWorldServer.Model;
using System;
using System.Collections.Concurrent;

namespace GameWorldServer.Tasks.Manager
{
    public sealed class CastingTaskManager : APeriodicTaskManager
    {
        static CastingTaskManager m_instance = null;
        static readonly object m_padlock = new object();
        public static CastingTaskManager Instance
        {
            get
            {
                lock (m_padlock)
                {
                    if (m_instance == null)
                    {
                        m_instance = new CastingTaskManager();
                    }
                    return m_instance;
                }
            }
        }

        readonly ConcurrentDictionary<uint, ICasteable> m_castingObjects;

        public CastingTaskManager() : base(100)
        {
            m_castingObjects = new ConcurrentDictionary<uint, ICasteable>();
        }

        public void Add(ICasteable casteable)
        {
            m_castingObjects.TryAdd(casteable.ObjectId, casteable);
        }
        public void Remove(ICasteable casteable)
        {
            m_castingObjects.TryRemove(casteable.ObjectId, out _);
        }
        public override void Run()
        {
            foreach (var item in m_castingObjects)
            {
                if (item.Value.EndCastTime <= DateTime.Now)
                {
                    EndCasting(item.Value);
                }
            }
        }
        void EndCasting(ICasteable casteable)
        {
            casteable.EndCast();
        }
    }
}
