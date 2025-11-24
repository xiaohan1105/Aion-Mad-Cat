using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Skills.Containers
{
    public class PlayerSkillList
    {
        #region Variables
        protected uint m_playerId;
        protected PlayerObject m_owner;
        protected byte m_stigmaBonusLvl;
        protected ConcurrentDictionary<ushort, PlayerSkill> m_skills;
        protected ConcurrentDictionary<ushort, PlayerStigmaSkill> m_stigmaSkills;
        protected ConcurrentDictionary<ushort, PlayerItemSkill> m_itemSkills;
        protected ConcurrentDictionary<ushort, List<PlayerSkill>> m_skillDelays;
        protected ConcurrentDictionary<int, List<PlayerSkill>> m_craftSkillDelays;
        protected PlayerChainSkillList m_chainSkillList;
        protected PlayerSkinSkillList m_skinSkillList;
        #endregion
        #region Properties
        public uint PlayerId => m_playerId;
        public PlayerObject Owner => m_owner;
        public IEnumerable<PlayerSkill> Skills => m_skills.Values;
        public IEnumerable<PlayerStigmaSkill> StigmaSkills => m_stigmaSkills.Values;
        public IEnumerable<PlayerStigmaSkill> VisionStigmaSkills => m_stigmaSkills.Values.Where(s => s.PlayerSkillType == PlayerSkillType.Vision);
        public IEnumerable<PlayerSkill> Delaies => m_skillDelays.SelectMany(s => s.Value);
        public IEnumerable<PlayerSkill> PassiveSkills => m_skills.Values.Where(s => s.IsPassive);
        public PlayerChainSkillList ChainSkillList => m_chainSkillList;
        public PlayerSkinSkillList SkinSkillList => m_skinSkillList;
        public byte StigmaBonusLvl { get => m_stigmaBonusLvl; set => m_stigmaBonusLvl = value; }
        public bool HasVisionStigmaSkill => m_stigmaSkills.Values.Any(s => s.PlayerSkillType == PlayerSkillType.Vision);
        public string VisionStigmaSkillName => m_stigmaSkills.Values.FirstOrDefault(s => s.PlayerSkillType == PlayerSkillType.Vision)?.GroupName ?? string.Empty;
        #endregion
        public PlayerSkillList(uint playerId)
        {
            m_playerId = playerId;
            m_skills = new ConcurrentDictionary<ushort, PlayerSkill>();
            m_stigmaSkills = new ConcurrentDictionary<ushort, PlayerStigmaSkill>();
            m_itemSkills = new ConcurrentDictionary<ushort, PlayerItemSkill>();
            m_skillDelays = new ConcurrentDictionary<ushort, List<PlayerSkill>>();
            m_chainSkillList = new PlayerChainSkillList();
            m_skinSkillList = new PlayerSkinSkillList(playerId);
        }
        public PlayerSkillList(uint playerId, IEnumerable<PlayerSkill> skills, IEnumerable<PlayerSkinSkill> skins) : this(playerId)
        {
            foreach (var s in skills)
            {
                m_skills.TryAdd(s.Id, s);
                s.SetSkillList(this);
                if (s.Cooltime > DateTime.MinValue)
                {
                    if (!m_skillDelays.ContainsKey(s.Template.DelayId))
                    {
                        m_skillDelays.TryAdd(s.Template.DelayId, new List<PlayerSkill>());
                    }
                    m_skillDelays[s.Template.DelayId].Add(s);
                }
            }
            m_skinSkillList = new PlayerSkinSkillList(playerId, skins);
        }
        public PlayerSkill this[ushort skillId] 
        { 
            get
            {
                if (m_skills.ContainsKey(skillId)) return m_skills[skillId];
                if (m_stigmaSkills.ContainsKey(skillId)) return m_stigmaSkills[skillId];
                if (m_itemSkills.ContainsKey(skillId)) return m_itemSkills[skillId];
                return null;
            } 
        }
        public IEnumerable<PlayerSkill> this[string groupName] => m_skills.Values.Where(s => s.GroupName == groupName).Concat(m_stigmaSkills.Values.Where(s => s.GroupName == groupName)).Concat(m_itemSkills.Values.Where(s => s.GroupName == groupName));
        public bool Contains(ushort skillId) => m_skills.ContainsKey(skillId) || m_stigmaSkills.ContainsKey(skillId);
        public bool Contains(string groupName) => m_stigmaSkills.Values.Count(s => s.GroupName == groupName) > 0 || m_skills.Values.Count(s => s.GroupName == groupName) > 0;
        public ushort GetLevel(ushort skillId) => Contains(skillId) ? m_skills[skillId].Level : (ushort)0;
        public void SetPlayer(PlayerObject player)
        {
            if (m_owner == null) m_owner = player;
        }
        public PlayerSkill Add(SkillTemplate template, ushort level = 1, SkillLearnTemplate learnTemplate = null, bool unSave = false)
        {
            PlayerSkill result = new PlayerSkill(m_playerId, template, level, learnTemplate, unSave);
            m_skills.TryAdd(result.Id, result);
            result.SetSkillList(this);
            return result;
        }
        public PlayerStigmaSkill AddStigma(ItemObject stigmaItem, SkillTemplate template, ushort level, SkillLearnTemplate learnTemplate)
        {
            var result = new PlayerStigmaSkill(this, stigmaItem, template, level, learnTemplate);
            m_stigmaSkills.TryAdd(result.Id, result);
            result.SetSkillList(this);
            return result;
        }
        public PlayerStigmaSkill AddVision(SkillTemplate template, ushort level, SkillLearnTemplate learnTemplate)
        {
            var result = new PlayerStigmaSkill(this, null, template, level, learnTemplate);
            m_stigmaSkills.TryAdd(result.Id, result);
            result.SetSkillList(this);
            return result;
        }
        public PlayerItemSkill AddItem(ItemObject item, SkillTemplate template, ushort level = 1)
        {
            var result = new PlayerItemSkill(m_playerId, item, template, level);
            m_itemSkills.TryAdd(result.Id, result);
            result.SetSkillList(this);
            return result;
        }
        public bool Add(PlayerSkill newPlayerSkill)
        {
            if (newPlayerSkill.PlayerId != m_playerId) newPlayerSkill.SetSkillList(this);
            if (newPlayerSkill is PlayerStigmaSkill)
                return m_stigmaSkills.TryAdd(newPlayerSkill.Id, newPlayerSkill as PlayerStigmaSkill);
            else if (newPlayerSkill is PlayerItemSkill)
                return m_itemSkills.TryAdd(newPlayerSkill.Id, newPlayerSkill as PlayerItemSkill);
            return m_skills.TryAdd(newPlayerSkill.Id, newPlayerSkill);
        }
        public bool AddRange(IEnumerable<PlayerSkill> newPlayerSkills)
        {
            bool result = true;
            foreach (var newSkill in newPlayerSkills)
            {
                if (newSkill.PlayerId != m_playerId) newSkill.SetSkillList(this);
                if (!m_skills.TryAdd(newSkill.Id, newSkill)) result = false;
            }
            return result;
        }
        public bool Remove(string skillGroupName)
        {
            return Remove(skillGroupName, out _);
        }
        public bool Remove(string skillGroupName, out IEnumerable<PlayerSkill> skills)
        {
            skills = this[skillGroupName];
            foreach (var skill in skills)
            {
                Remove(skill.Id);
            }
            return true;
        }
        public bool Remove(ushort skillId)
        {
            return Remove(skillId, out _);
        }
        public bool Remove(ushort skillId, out PlayerSkill removedSkill)
        {
            bool result;
            if (m_skills.ContainsKey(skillId))
                return m_skills.TryRemove(skillId, out removedSkill);
            else if (m_stigmaSkills.ContainsKey(skillId))
            {
                PlayerStigmaSkill stigmaSkill;
                result = m_stigmaSkills.TryRemove(skillId, out stigmaSkill);
                removedSkill = stigmaSkill;
            }
            else
            {
                PlayerItemSkill itemSkill;
                result = m_itemSkills.TryRemove(skillId, out itemSkill);
                removedSkill = itemSkill;
            }
            return result;
        }
        public bool RemoveRange(IEnumerable<ushort> skillIds)
        {
            bool result = true;
            foreach (var skillId in skillIds)
            {
                if (!Remove(skillId)) result = false;
            }
            return result;
        }
        public DateTime GetDelay(ushort delayId) => m_skillDelays[delayId].ElementAtOrDefault(0)?.Cooltime ?? DateTime.MinValue;
        public void SetDelay(ushort delayId, DateTime delay)
        {
            if (!m_skillDelays.ContainsKey(delayId))
            {
                var skills = m_skills.Where(s => s.Value.Template.DelayId == delayId).Select(k => k.Value);
                m_skillDelays.TryAdd(delayId, new List<PlayerSkill>(skills));
                return;
            }
            var delaies = m_skillDelays[delayId];
            foreach (var skill in delaies)
            {
                skill.Cooltime = delay;
            }
        }
        public void SetNullDelay(ushort delayId)
        {
            if (m_skillDelays.ContainsKey(delayId))
            {
                var delaies = m_skillDelays[delayId];
                foreach (var skill in delaies)
                {
                    skill.Cooltime = DateTime.MinValue;
                }
            }
        }
        public void SetNullDelaies()
        {
            foreach (var item in m_skillDelays)
            {
                foreach (var skill in item.Value)
                {
                    skill.Cooltime = DateTime.MinValue;
                }
            }
            foreach (var item in m_craftSkillDelays)
            {
                foreach (var skill in item.Value)
                {
                    skill.Cooltime = DateTime.MinValue;
                }
            }
        }
        public bool RemoveDelay(ushort delayId)
        {
            return m_skillDelays.TryRemove(delayId, out _);
        }
        public void RemoveNullDelay()
        {
            DateTime time;
            foreach (var item in m_skillDelays)
            {
                time = item.Value.ElementAtOrDefault(0)?.Cooltime ?? DateTime.MinValue;
                if (time == DateTime.MinValue || time < DateTime.Now)
                {
                    foreach (var skill in item.Value)
                    {
                        skill.Cooltime = DateTime.MinValue;
                    }
                    m_skillDelays.TryRemove(item.Key, out _);
                }
            }
        }
        public bool IsDisabled(ushort delayId)
        {
            if (!m_skillDelays.ContainsKey(delayId)) return true;
            DateTime delay = m_skillDelays[delayId].ElementAtOrDefault(0)?.Cooltime ?? DateTime.MinValue;//TODO not datetime

            if (delay < DateTime.Now) return false;

            return true;
        }
    }
}
