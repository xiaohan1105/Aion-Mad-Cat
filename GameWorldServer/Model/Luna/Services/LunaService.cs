using Common.Database;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Luna.Enums;
using GameWorldServer.Model.Luna.Templates;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Luna.Services
{
    public sealed class LunaService : Singleton<LunaService>
    {
        #region Variables
        static readonly object m_dailyLightRecipeslock = new object();
        static readonly object m_dailyDarkRecipeslock = new object();
        static int m_craftBoxItemId = 188055460;
        Dictionary<int, LunaRecipeTemplate> m_dailyLightRecipes;//TODO Special recipes
        Dictionary<int, LunaRecipeTemplate> m_dailyDarkRecipes;//TODO Special recipes
        #endregion
        #region Properties

        #endregion
        public LunaService()
        {
            GenerateDailyRecipes();
        }
        public void GenerateDailyRecipes()
        {
            var lightRecipes = DataManager.Instance.LunaRecipeTemplates.GetGroup(LuneRecipeGroup.NormalToday, Race.PcLight);
            var darkRecipes = DataManager.Instance.LunaRecipeTemplates.GetGroup(LuneRecipeGroup.NormalToday, Race.PcLight);
            HashSet<LunaRecipeTemplate> dailyLightRecipes = new HashSet<LunaRecipeTemplate>();
            HashSet<LunaRecipeTemplate> dailyDarkRecipes = new HashSet<LunaRecipeTemplate>();
            do
            {
                dailyLightRecipes.Add(lightRecipes.ElementAt(Utility.Random.Next(lightRecipes.Count())));
            } while (dailyLightRecipes.Count() < 10);
            do
            {
                dailyDarkRecipes.Add(darkRecipes.ElementAt(Utility.Random.Next(darkRecipes.Count())));
            } while (dailyDarkRecipes.Count() < 10);

            lock (m_dailyLightRecipeslock)
            {
                m_dailyLightRecipes = dailyLightRecipes.ToDictionary(r => r.Id);
            }
            lock (m_dailyDarkRecipeslock)
            {
                m_dailyDarkRecipes = dailyLightRecipes.ToDictionary(r => r.Id);
            }
        }

        public ICollection<LunaRecipeTemplate> GetDailyRecipes(Race race)
        {
            if (race == Race.PcLight)
            {
                lock (m_dailyLightRecipeslock)
                {
                    return m_dailyLightRecipes.Values;
                }
            }
            else
            {
                lock (m_dailyDarkRecipeslock)
                {
                    return m_dailyDarkRecipes.Values;
                }

            }
        }
        public void Craft(PlayerObject player, int recipeId)
        {
            var recipes = player.Race == Race.PcLight ? m_dailyLightRecipes : m_dailyDarkRecipes;

            if (!recipes.ContainsKey(recipeId)) return;
            var recipe = recipes[recipeId];

            var rnd = Utility.Random.Next(100);

            bool result = player.AdminSettings.Enchant100 ? true : recipe.CombineRate >= rnd;

            if (player.IsAdmin)
            {
                player.SendMessage($"Luna Craft Rate: {recipe.CombineRate} Rnd: {rnd} Enchant100: {player.AdminSettings.Enchant100}");
            }

            foreach (var component in recipe.Components)
            {
                ItemService.DeleteItems(player, component.ComponentName, component.Quantity);
            }

            if (result)
                ItemService.AddNewItem(player, recipe.Product, recipe.ProductQuantity, player.Name);

            player.PlayerController.OnUpdateLunaCraft(recipe.ProductId, recipe.ProductQuantity, result);
        }

        public void CraftBox(PlayerObject player)
        {
            int price = GetPrice(player.Luna, 1);
            player.Connection.Account.LunaPoint -= price;
            AddConsume(player, price);
            player.PlayerController.OnUpdateLunaPoint();
            player.PlayerController.OnUpdateLunaCraft(m_craftBoxItemId, 1, true);
            player.PlayerController.OnUpdateLunaCosts(player.Luna.GetCost(1));
            ItemService.AddNewItem(player, m_craftBoxItemId);
        }
        public void BuyCraftMaterials(PlayerObject player, int itemId, long count)
        {
            var template = DataManager.Instance.ItemTemplates[itemId];
            if (template == null) return;

            var lunaPrice = template.LunaPrice * count;

            ItemService.AddNewItem(player, itemId, count);

            player.Connection.Account.LunaPoint -= lunaPrice;
            AddConsume(player, (int)lunaPrice);
            player.PlayerController.OnUpdateLunaPoint();
            player.PlayerController.OnBuyLunaCraftMaterials();
        }
        public void WardrobeExtendSlot(PlayerObject player)
        {
            var price = GetPrice(player.Luna, 2);

            player.Luna.AddSlot(1);
            player.PlayerController.OnUpdateLunaWardrobeSlots();

            if (price > 0)
            {
                AddConsume(player, price);
                player.Connection.Account.LunaPoint -= price;
                player.PlayerController.OnUpdateLunaPoint();
            }

            player.PlayerController.OnUpdateLunaCosts(player.Luna.GetCost(2));
        }
        public void WardrobeAction(PlayerObject player, byte slot, uint itemObjectId)
        {
            var item = ItemService.RemoveItem(player, itemObjectId);
            var price = GetPrice(player.Luna, 2 + slot);
            if (price > 0)
            {
                AddConsume(player, price);
                player.Connection.Account.LunaPoint -= price;
                player.PlayerController.OnUpdateLunaPoint();
            }
            player.PlayerController.OnUpdateLunaCosts(player.Luna.GetCost(2 + slot));
            player.PlayerController.OnUpdateLunaWardrobeItem(item.TemplateId, slot, false);
        }
        public void WardrobeAppearance(PlayerObject player, byte slot, uint itemObjectId, bool removeAppearance)
        {
            var item = player.Inventory.GetItem(itemObjectId);
        
            if (removeAppearance)
            {
                item.ModelId = item.TemplateId;
            }
            else
            {
                item.ModelId = player.Luna.Wardrobes[slot];
                var price = GetPrice(player.Luna, 11);
                if (price > 0)
                {
                    AddConsume(player, price);
                    player.Connection.Account.LunaPoint -= price;
                    player.PlayerController.OnUpdateLunaPoint();
                }
                player.PlayerController.OnUpdateLunaCosts(player.Luna.GetCost(11));
            }
            ItemService.UpdateItem(player, item, AionObject.Items.Enums.ItemUpdateType.StatsChange);
        }
        public static void AddConsume(PlayerObject player, int point)
        {
            var oldKeys = player.Luna.Keys;

            var rewards = DataManager.Instance.LunaConsumeRewardTemplates.Values.Where(l => l.LunaSumCount > player.Luna.Consume);

            player.Luna.AddCosume(point);

            foreach (var reward in rewards)
            {
                if (reward.LunaSumCount > player.Luna.Consume)
                {
                    player.Luna.AddKey(reward.GachaCost);
                    ItemService.AddNewItem(player, reward.Create_1, reward.Num_1);
                    ItemService.AddNewItem(player, reward.Create_2, reward.Num_2);
                }
            }
            player.PlayerController.OnUpdateLunaConsume();
            if (oldKeys != player.Luna.Keys)
                player.PlayerController.OnUpdateLunaKeys();
        }
        public static int GetPrice(PlayerLuna luna, int costId)
        {
            luna.AddCost(costId);

            var cost = luna.GetCost(costId);

            cost.Turns++;

            var template = DataManager.Instance.LunaCostTemplates[costId];

            if (template == null) return 0;

            if (cost.Turns < template.FreeTurn)
                return 0;
            else
                return template.GetPrice(cost.Turns - template.FreeTurn);
        }
        public static PlayerLuna GetPlayerLuna(uint playerId)
        {
            var luna = GameDbCollection.Instance.Lunas.Query
                .Join<DBPlayerLunaCost>(l => l.PlayerId).LeftJoin(c => c.PlayerId)
                .Where(l => l.PlayerId).Equal(playerId).Execute().GetObject().CastObject<PlayerLuna>();
            luna.InitialzeCosts(luna.DBPlayerLuna.GetJoinDatas<DBPlayerLunaCost>().CastObjects<PlayerLunaCost>());
            return luna;
        }
    }
}
