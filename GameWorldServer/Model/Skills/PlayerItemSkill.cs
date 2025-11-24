using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.Skills
{
    public class PlayerItemSkill : PlayerSkill
    {
        #region Varibales
        protected ItemObject m_item;
        #endregion
        #region Properties
        public override PlayerSkillType PlayerSkillType => PlayerSkillType.Item;
        #endregion
        public PlayerItemSkill(uint playerId, ItemObject item, SkillTemplate template, ushort level) : base(playerId, template, level, null, true)
        {
            m_item = item;
        }
    }
}
