using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Model.Craft.Services;
using GameWorldServer.Model.Recipes.Services;
using GameWorldServer.Model.Recipes.Templates;
using System;

namespace GameWorldServer.Model.Craft
{
    public class CraftingTask : ICasteable
    {
        #region Variables
        protected SimpleTask m_task;
        protected PlayerObject m_caster;
        protected CombineRecipeTemplate m_recipe;
        protected CraftingStatus m_status;
        protected CraftCritType m_critType;
        protected ItemTemplate m_productTemplate;
        protected int m_currentSuccessValue;
        protected int m_currentFailureValue;
        #endregion
        #region Properties
        public uint ObjectId => m_caster.ObjectId;
        public ItemTemplate Product => m_productTemplate;
        public CombineRecipeTemplate Recipe => m_recipe;
        public CraftingStatus Status => m_status;
        public ushort SkillId => m_recipe.CombineSkill.GetSkillId();
        public int CurrentSuccess => m_currentSuccessValue;
        public int CurrentFailure => m_currentFailureValue;
        public DateTime EndCastTime => DateTime.Now;
        public short SkillLvlDiff => (short)MathF.Abs(m_caster.SkillList[m_recipe.CombineSkill.GetSkillId()].Level - m_recipe.RequiredSkillpoint);
        #endregion
        public CraftingTask(PlayerObject caster, CombineRecipeTemplate recipe)
        {
            m_caster = caster;
            m_recipe = recipe;
            m_productTemplate = DataManager.Instance.ItemTemplates[m_recipe.Product];
            m_status = CraftingStatus.Initialize;
        }
        public void StartCast()
        {
            m_caster.PlayerController.CastingObject = this;
            OnStart();
            m_task = ThreadPoolManager.Schedule($"{m_caster} crafting...", () =>
            {
                if (m_caster == null)
                {
                    m_task?.Deactivate();
                }
                else if (OnUpdateProc())
                {
                    EndCast();
                    m_task?.Deactivate();
                }
            }, 2000, 1600);
        }
        public void CancelCast()
        {
            m_status = CraftingStatus.Canceled;
            m_caster.PlayerController.OnUpdateCraft(1330051);
            m_caster.PlayerController.OnUpdateCraftAnimation(2);
            m_caster.PlayerController.CastingObject = null;
        }

        public void EndCast()
        {
            m_caster.PlayerController.CastingObject = null;
        }
        protected void Analyze()
        {
            if (MathF.Sqrt((float)(SkillLvlDiff / 450f * 100f + Utility.Random.NextDouble() * 10f)) < 0)
            {
                m_currentFailureValue -= m_recipe.CombineFailure;
            }
            else
            {
                m_currentSuccessValue += m_recipe.CombineDifficulty;
            }

            if (m_caster.AdminSettings.Enchant100)
                m_currentSuccessValue = m_recipe.ProgressSuccessAdj;

            if (m_currentSuccessValue >= m_recipe.ProgressSuccessAdj)
                m_currentSuccessValue = m_recipe.ProgressSuccessAdj;
            else if (m_currentFailureValue >= m_recipe.ProgressFailureAdj)
                m_currentFailureValue = m_recipe.ProgressFailureAdj;
        }
        public void OnStart()
        {
            m_currentSuccessValue = 0;
            m_currentFailureValue = 0;

            if (m_recipe.MaxProductionCount.HasValue && 0 >= m_recipe.MaxProductionCount.Value)//TODO Recipes
            {
                RecipeService.RemoveRecipe(m_caster, m_recipe.Id);
            }
            m_caster.PlayerController.OnUpdateCraft(1330048);
            OnUpdateProc();
            m_caster.PlayerController.OnUpdateCraftAnimation(0);
            m_caster.PlayerController.OnUpdateCraftAnimation(1);
        }
        protected bool OnUpdateProc()
        {
            m_status = CraftingStatus.UpdateProc;
            if (m_currentSuccessValue == m_recipe.ProgressSuccessAdj)
                return OnSuccessFinish();
            if (m_currentFailureValue == m_recipe.ProgressFailureAdj)
                return OnFailureFinish();

            Analyze();

            m_caster.PlayerController.OnUpdateCraft();

            return false;
        }
        protected bool OnSuccessFinish()
        {
            //TODO Crit
            m_status = CraftingStatus.Success;

            m_caster.PlayerController.OnUpdateCraftAnimation(2);
            m_caster.PlayerController.OnUpdateCraft();
            CraftService.FinishCraft(m_caster);
            return true;
        }
        protected bool OnFailureFinish()
        {
            m_status = CraftingStatus.Failed;
            m_caster.PlayerController.OnUpdateCraft(1330050);
            m_caster.PlayerController.OnUpdateCraftAnimation(3);
            EndCast();
            return true;
        }
    }
}
