using Common.Database;
using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Model.Recipes.Containers;
using GameWorldServer.Model.Recipes.Templates;
using GameWorldServer.Network.Aion.Server;
using System.Linq;

namespace GameWorldServer.Model.Recipes.Services
{
    public class RecipeService
    {
        public static void AddRecipe(PlayerObject player, string recipeName)
        {
            if (!DataManager.Instance.CombineRecipes.Contains(recipeName)) return;
            var template = DataManager.Instance.CombineRecipes[recipeName];
            AddRecipe(player, template);
        }
        public static void AddRecipe(PlayerObject player, int recipeId)
        {
            if (!DataManager.Instance.CombineRecipes.Contains(recipeId)) return;
            var template = DataManager.Instance.CombineRecipes[recipeId];
            AddRecipe(player, template);
        }

        private static void AddRecipe(PlayerObject player, CombineRecipeTemplate template)
        {
            PlayerRecipe newRecipe;
            player.RecipeList.Add(newRecipe = new PlayerRecipe(player.ObjectId, template.Id));
            player.PlayerController.OnNewRecipe(newRecipe);
            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_CRAFT_RECIPE_LEARN(template.Id, player.Name));
        }
        public static void RemoveRecipe(PlayerObject player, string recipeName)
        {
            if (!DataManager.Instance.CombineRecipes.Contains(recipeName)) return;
            var template = DataManager.Instance.CombineRecipes[recipeName];
            RemoveRecipe(player, template);
        }
        public static void RemoveRecipe(PlayerObject player, int recipeId)
        {
            if (!DataManager.Instance.CombineRecipes.Contains(recipeId)) return;
            var template = DataManager.Instance.CombineRecipes[recipeId];
            RemoveRecipe(player, template);
        }
        private static void RemoveRecipe(PlayerObject player, CombineRecipeTemplate template)
        {
            PlayerRecipe removedRecipe;
            if (player.RecipeList.Remove(template.Id, out removedRecipe))
                player.PlayerController.OnRemoveRecipe(removedRecipe);
        }
        public static void LearnAutoRecipes(PlayerObject player, CombineSkill combineSkill, ushort skillLvl)
        {
            var recipes = DataManager.Instance.CombineRecipes.Values.Where(c => c.CombineSkill == combineSkill && c.RequiredSkillpoint <= skillLvl && c.QualificationRace == player.Race);
            foreach (var recipe in recipes)
            {
                AddRecipe(player, recipe);
            }
        }
    }
}
