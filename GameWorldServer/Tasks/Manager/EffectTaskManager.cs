using GameWorldServer.Model.AionObject.Effects;
using System;
using System.Collections.Concurrent;

namespace GameWorldServer.Tasks.Manager
{
    public sealed class EffectTaskManager : APeriodicTaskManager
    {
        static EffectTaskManager m_instance = null;
        static readonly object m_padlock = new object();
        public static EffectTaskManager Instance
        {
            get
            {
                lock (m_padlock)
                {
                    if (m_instance == null)
                    {
                        m_instance = new EffectTaskManager();
                    }
                    return m_instance;
                }
            }
        }

        readonly ConcurrentDictionary<uint, SkillEffect> m_skillsEffects;

        public EffectTaskManager() : base(100)
        {
            m_skillsEffects = new ConcurrentDictionary<uint, SkillEffect>();
        }

        public void Add(SkillEffect effect)
        {
            m_skillsEffects.TryAdd(effect.ObjectId, effect);
        }
        public void Remove(SkillEffect effect)
        {
            m_skillsEffects.TryRemove(effect.ObjectId, out _);
        }
        public override void Run()
        {
            foreach (var item in m_skillsEffects)
            {
                if (item.Value.EndTime <= DateTime.Now)
                {
                    EndEffect(item.Value);
                }
            }
        }
        void EndEffect(SkillEffect effect)
        {
            effect?.EndEffect();
        }
    }
}
