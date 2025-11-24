using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Tasks.Manager;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GameWorldServer.Model.Skills.Containers
{
    public class PlayerSkinSkillList
    {
        #region Variables
        protected uint m_playerId;
        protected PlayerObject m_owner;
        protected ConcurrentDictionary<short, PlayerSkinSkill> m_skinSkills;
        #endregion
        #region Properties
        public uint PlayerId => m_playerId;
        public PlayerObject Owner => m_owner;
        public ICollection<PlayerSkinSkill> SkinSkills => m_skinSkills.Values;
        #endregion
        public PlayerSkinSkillList(uint playerId)
        {
            m_playerId = playerId;
            m_skinSkills = new ConcurrentDictionary<short, PlayerSkinSkill>();
        }
        public PlayerSkinSkillList(uint playerId, IEnumerable<PlayerSkinSkill> skinSkills) : this(playerId)
        {
            foreach (var s in skinSkills)
            {
                m_skinSkills.TryAdd(s.Id, s);
            }
        }
        public void InitializeExpirables(PlayerObject player)
        {
            foreach (var skin in m_skinSkills.Values)
            {
                if (skin.DispearTime.HasValue && skin.DispearTime.Value != DateTime.MinValue)
                    ExpirableTaskManager.Instance.Add(skin, player);
            }
        }
        public bool Contains(short skinId) => m_skinSkills.ContainsKey(skinId);
        public PlayerSkinSkill this[short skinId]
        {
            get
            {
                if (m_skinSkills.ContainsKey(skinId)) return m_skinSkills[skinId];
                return null;
            }
        }
        public void SetPlayer(PlayerObject player)
        {
            if (m_owner == null) m_owner = player;
        }
        public PlayerSkinSkill Add(SkillSkinTemplate template, DateTime? expireTime = null)
        {
            PlayerSkinSkill result = new PlayerSkinSkill(m_playerId, (short)template.Id, true, expireTime);
            m_skinSkills.TryAdd(result.Id, result);
            return result;
        }
        public bool Remove(short id) => Remove(id, out _);
        public bool Remove(short id, out PlayerSkinSkill removed)
        {
            return m_skinSkills.TryRemove(id, out removed);
        }
    }
}
