using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.Skills.Containers;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.Skills
{
    public class PlayerStigmaSkill : PlayerSkill
    {
        #region Varibales
        protected PlayerSkillList m_playerSkillList;
        protected ItemObject m_stigmaItem;
        #endregion
        #region Properties
        public override PlayerSkillType PlayerSkillType => m_learnTemplate.PlayerSkillType;
        public override ushort Level => (ushort)(base.Level + (m_stigmaItem?.EnchantLevel ?? 0) + m_playerSkillList.StigmaBonusLvl);
        public ushort LevelWithoutBonus => base.Level;
        public override byte BonusLevel => (byte)((m_stigmaItem?.EnchantLevel ?? 0) + m_playerSkillList.StigmaBonusLvl + m_cpBonusLvl);
        #endregion
        public PlayerStigmaSkill(PlayerSkillList skillList, ItemObject stigmaItem, SkillTemplate template, ushort level, SkillLearnTemplate learnTemplate) : base(skillList.PlayerId, template, level, learnTemplate, true)
        {
            m_playerSkillList = skillList;
            m_stigmaItem = stigmaItem;
        }
    }
}
