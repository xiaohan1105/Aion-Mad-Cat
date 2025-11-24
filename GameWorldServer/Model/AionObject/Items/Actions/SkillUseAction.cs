using GameWorldServer.Model.Skills.Services;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class SkillUseAction : AItemAction
    {
        #region Variables
        protected string m_skillName;
        protected byte m_skillLevel;
        #endregion
        public SkillUseAction(string skillName, byte skillLevel)
        {
            m_skillName = skillName;
            m_skillLevel = skillLevel;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            return true;
        }

        public override void Action(ItemUseEnv itemUseEnv)
        {
            SkillService.GetSkill(itemUseEnv.Player, m_skillName, itemUseEnv.Player.ObjectId, m_skillLevel, 0, 0, default, null, itemUseEnv.UsingItem.Template).UseSkill();//TODO
        }
    }
}
