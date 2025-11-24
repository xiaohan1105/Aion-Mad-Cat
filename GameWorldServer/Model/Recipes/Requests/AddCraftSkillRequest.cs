using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Model.Recipes.Services;
using GameWorldServer.Model.Requests;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Recipes.Requests
{
    public class AddCraftSkillRequest : ARequestResponseHandler
    {
        #region Variables
        ushort m_skillLvl;
        CombineSkill m_combineSkill;
        long m_price;
        #endregion

        public AddCraftSkillRequest(ACreatureObject requester, CombineSkill combineSkill, ushort skillLvl, long price) : base(requester)
        {
            m_combineSkill = combineSkill;
            m_skillLvl = skillLvl;
            m_price = price;
        }

        protected override void Accept(PlayerObject responser)
        {
            if (ItemService.RemoveKinah(responser, m_price))
            {
                var combSkill = responser.SkillList[m_combineSkill.GetSkillId()];
                if (combSkill == null)
                {
                    SkillService.AddCombineSkill(responser, m_combineSkill, m_skillLvl);
                }
                else
                {
                    combSkill.Level = m_skillLvl;
                    SkillService.UpdateSkill(responser, m_combineSkill.GetSkillId(), 1330004);
                }
                RecipeService.LearnAutoRecipes(responser, m_combineSkill, m_skillLvl);
            }
            else
            {
                responser.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_NOT_ENOUGH_MONEY);
            }
        }

        protected override void Deny(PlayerObject responser)
        {

        }
    }
}
