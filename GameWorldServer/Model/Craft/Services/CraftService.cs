using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Model.Recipes.Requests;
using GameWorldServer.Model.Recipes.Templates;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Craft.Services
{
    public class CraftService
    {
        public static void StartCraft(PlayerObject player, int recipeId, uint targetObjecId = 0, byte type = 1)
        {
            if (!DataManager.Instance.CombineRecipes.Contains(recipeId)) return;
            
            var recipeTemplate = DataManager.Instance.CombineRecipes[recipeId];

            if (recipeTemplate.RequireDp.HasValue && recipeTemplate.RequireDp.Value <= player.PlayerStats.DamagePoint)
            {
                player.PlayerStats.ReductDamagePoint(recipeTemplate.RequireDp.Value);
            }
            else return;

            var craftingTask = new CraftingTask(player, recipeTemplate);
            craftingTask.StartCast();
        }
        public static void FinishCraft(PlayerObject player)
        {
            if (player.PlayerController.CastingObject is CraftingTask)
            {
                var craftTask = player.PlayerController.CastingObject as CraftingTask;
                int xpReward = (int)((0.008 * (craftTask.Recipe.RequiredSkillpoint + 100) * (craftTask.Recipe.RequiredSkillpoint + 100) + 60));

                ItemService.AddNewItem(player, craftTask.Product.Id, craftTask.Recipe.ProductQuantity, player.Name);
                if (craftTask.Recipe.CraftDelayId.HasValue)
                    player.RecipeList.SetDelay((ushort)craftTask.Recipe.CraftDelayId.Value, craftTask.Recipe.CraftDelayTime * 1000 + Utility.CurrentUnixMillisec);
                //TODO Exp
            }
        }
        public static void LearnCombineSkillByNpc(PlayerObject player, NpcObject npc)
        {
            var combineSkill = npc.NpcTemplate.GatherSkillLevelup;
            if (player.Level < combineSkill.GetMinLevel()) return;

            //TODO Max crafting skills check

            var skillTemplate = DataManager.Instance.SkillTemplates[combineSkill.GetSkillId()];

            if (skillTemplate == null) return;

            ushort skillLvl = player.SkillList.GetLevel(combineSkill.GetSkillId());

            switch (skillLvl)
            {
                case 399:
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_CRAFT_CANT_EXTEND_MONEY);
                    return;
                case 449:
                    if (combineSkill == CombineSkill.Gathering_b || combineSkill == CombineSkill.AerialGathering)
                    {
                        player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_DONT_RANK_UP);
                        return;
                    }
                    break;
                case 499:
                    if (false)//TODO check
                    {
                        player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_CRAFT_CANT_EXTEND_GRAND_MASTER);
                        return;
                    }
                    if (combineSkill == CombineSkill.Gathering_b || combineSkill == CombineSkill.AerialGathering)
                    {
                        player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_CRAFT_CANT_EXTEND_GRAND_MASTER);
                        return;
                    }
                    break;
                default:
                    break;
            }
            var request = new AddCraftSkillRequest(npc, combineSkill, ++skillLvl, 0);
            player.PlayerController.Request(SP_QuestionDialog.STR_CRAFT_ADDSKILL_CONFIRM, request, 0, skillTemplate.Description.AionId, "price!!!");
        }
        protected static bool CheckCraft(PlayerObject player, CombineRecipeTemplate recipe)
        {
            if (!player.SkillList.Contains(recipe.CombineSkill.GetSkillId())) return false;
            if (player.SkillList[recipe.CombineSkill.GetSkillId()].Level < recipe.RequiredSkillpoint) return false;
            if (recipe.CraftDelayId.HasValue && player.RecipeList.IstDisabled(recipe.CraftDelayId.Value)) return false;
            if (!player.RecipeList.Contains(recipe.Id)) return false;
            if (player.Inventory.IsFull) return false;
            if (recipe.RequireDp > 0 && player.PlayerStats.DamagePoint < recipe.RequireDp) return false;

            return true;
        }
    }
}
