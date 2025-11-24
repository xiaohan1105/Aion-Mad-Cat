using Common.Database;
using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.Skills.Containers;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.Skills
{
    public class PlayerSkill : ICreatureSkill
    {
        #region Variables
        protected PlayerSkillList m_owner;
        protected DBPlayerSkill m_dBPlayerSkill;
        protected SkillTemplate m_template;
        protected SkillLearnTemplate m_learnTemplate;
        protected byte m_bonusLvl;
        protected byte m_cpBonusLvl;
        #endregion
        #region Properties
        public DBPlayerSkill DBPlayerSkill => m_dBPlayerSkill;
        public uint PlayerId => m_dBPlayerSkill.PlayerId;
        public ushort Id => m_dBPlayerSkill.Id;
        public ushort LearnId => m_dBPlayerSkill.LearnId;
        public virtual ushort Level { get => (ushort)(m_dBPlayerSkill.Level + m_bonusLvl + m_cpBonusLvl); set => m_dBPlayerSkill.Level = value; }
        public virtual byte BonusLevel => (byte)(m_bonusLvl + m_cpBonusLvl);
        public DateTime Cooltime { get => m_dBPlayerSkill.Cooltime; set => m_dBPlayerSkill.Cooltime = value; }
        public byte CpBonusLvl { get => m_cpBonusLvl; set => m_cpBonusLvl = value; }
        public DateTime AddedTime => m_dBPlayerSkill.AddedTime;
        public SkillTemplate Template => m_template;
        public SkillLearnTemplate LearnTemplate => m_learnTemplate;
        public int NameId => m_template?.Description.AionId ?? 0;
        public string GroupName => m_template?.GroupName ?? "";
        public virtual PlayerSkillType PlayerSkillType => PlayerSkillType.Normal;
        public bool IsPassive => m_template?.ActivationAttr == ActivationAttribute.Passive;
        #endregion
        public PlayerSkill(DBPlayerSkill dBPlayerSkill)
        {
            m_dBPlayerSkill = dBPlayerSkill;
            m_learnTemplate = DataManager.Instance.SkillLearns[m_dBPlayerSkill.LearnId];
            m_template = DataManager.Instance.SkillTemplates[m_dBPlayerSkill.Id];
        }

        public PlayerSkill(uint playerId, SkillTemplate template, ushort level = 1, bool unSave = false)
        {
            m_dBPlayerSkill = new DBPlayerSkill(playerId, 0, template.Id, level);
            if (unSave)
                m_dBPlayerSkill.PersistentState = PersistentState.None;
            m_template = template;
        }

        public PlayerSkill(uint playerId, SkillTemplate template, ushort level = 1, SkillLearnTemplate learnTemplate = null, bool unSave = false)
        {
            m_dBPlayerSkill = new DBPlayerSkill(playerId, learnTemplate?.Id ?? 0, template.Id, level);
            if (unSave)
                m_dBPlayerSkill.PersistentState = PersistentState.None;
            m_learnTemplate = learnTemplate;
            m_template = template;
        }
        public void AddBonusLvl(byte addLvl) => m_bonusLvl += addLvl;
        public void SubBonusLvl(byte addLvl) => m_bonusLvl -= addLvl;
        internal void SetSkillList(PlayerSkillList skillList)
        {
            if (m_owner == null) 
            {
                m_owner = skillList;
                if (m_dBPlayerSkill.PlayerId != m_owner.PlayerId)
                    m_dBPlayerSkill.PlayerId = m_owner.PlayerId;
            }
        }

        public override bool Equals(object obj)
        {
            return obj is PlayerSkill skill &&
                   PlayerId == skill.PlayerId &&
                   Id == skill.Id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(PlayerId, Id);
        }
    }
}
