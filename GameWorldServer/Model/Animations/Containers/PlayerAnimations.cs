using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Animations.Enums;
using GameWorldServer.Model.Animations.Templates;
using GameWorldServer.Tasks.Manager;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Animations.Containers
{
    public class PlayerAnimations
    {
        #region Variables
        protected uint m_playerId;
        protected Dictionary<short, PlayerAnimation> m_animations;
        protected Dictionary<AnimType, PlayerAnimation> m_activeAnimations;
        #endregion
        #region Properties
        public uint PlayerId => m_playerId;
        public short Count => (short)m_animations.Count;
        public IEnumerable<PlayerAnimation> Animations => m_animations.Values;
        public IEnumerable<PlayerAnimation> ActiveAnimations => m_activeAnimations.Values;
        #endregion
        public PlayerAnimations(uint playerId)
        {
            m_playerId = playerId;
            m_animations = new Dictionary<short, PlayerAnimation>();
            m_activeAnimations = new Dictionary<AnimType, PlayerAnimation>(Enum.GetValues<AnimType>().Length);
            foreach (AnimType type in Enum.GetValues<AnimType>())
            {
                m_activeAnimations.Add(type, default);
            }
        }
        public PlayerAnimations(uint playerId, IEnumerable<PlayerAnimation> animations)
        {
            m_playerId = playerId;
            m_animations = animations.ToDictionary(a => a.Id);
            m_activeAnimations = new Dictionary<AnimType, PlayerAnimation>(Enum.GetValues<AnimType>().Length);
            foreach (AnimType type in Enum.GetValues<AnimType>())
            {
                m_activeAnimations.Add(type, m_animations.Values.FirstOrDefault(a => a.Template.Type == type && a.Active));
            }
        }
        public PlayerAnimation this[short animId] => m_animations.ContainsKey(animId) ? m_animations[animId] : null;
        public bool Contains(short animId) => m_animations.ContainsKey(animId);
        public bool Contains(string animName) => m_animations.Any(t => t.Value.Template.Name == animName);
        public void InitializeExpirables(PlayerObject player)
        {
            foreach (var anim in m_animations.Values)
            {
                if (anim.DispearTime.HasValue && anim.DispearTime.Value != DateTime.MinValue)
                    ExpirableTaskManager.Instance.Add(anim, player);
            }
        }
        public bool AddAnimation(CustomAnimationTemplate template, int minutes, out PlayerAnimation newAnim)
        {
            newAnim = null;
            if (m_animations.ContainsKey((short)template.Id)) return false;
            m_animations.Add((short)template.Id, newAnim = new PlayerAnimation(m_playerId, template, minutes == 0 ? default : DateTime.Now.AddMinutes(minutes)));
            m_activeAnimations[template.Type] = newAnim;
            return true;
        }
        public bool Remove(short id)
        {
            return Remove(id, out _);
        }
        public bool Remove(short id, out PlayerAnimation animation)
        {
            animation = null;
            if (!m_animations.Remove(id, out animation)) return false;

            if (animation.Active)
                m_activeAnimations[animation.Template.Type] = default;

            GameDbCollection.Instance.Animations.RemoveObject(animation.DBPlayerAnimation);

            return true;
        }

        public void SetActive(short animationId, AnimType type)
        {
            PlayerAnimation anim;
            m_animations.TryGetValue(animationId, out anim);

            var oldAnim = m_activeAnimations[type];
            if (oldAnim != null) oldAnim.Active = false;

            if (anim != null) anim.Active = true;
            m_activeAnimations[type] = anim;
        }
    }
}
