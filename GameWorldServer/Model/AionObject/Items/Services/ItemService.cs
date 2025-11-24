using Common.Database;
using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Factories;
using GameWorldServer.Model.AionObject.Items.ItemStones;
using GameWorldServer.Model.AionObject.Items.ItemStones.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates.JumpingItem;

namespace GameWorldServer.Model.AionObject.Items.Services
{
    public class ItemService
    {
        public static List<ItemObject> GetPlayerItems(uint playerId, int accountId)
        {
            List<ItemObject> storageItems = new List<ItemObject>();
            storageItems.AddRange(GameDbCollection.Instance.Items.Query
                .Join<DBItemStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBIdianStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBGodStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBItemEnchantmentRandomRange>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Where(i => i.PlayerId).Equal(playerId).Execute().GetObjects().CastObjects<ItemObject>());
            storageItems.AddRange(GameDbCollection.Instance.Items.Query
                .Join<DBItemStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBIdianStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBGodStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBItemEnchantmentRandomRange>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Where(i => i.AccountId).Equal(accountId).Execute().GetObjects().CastObjects<ItemObject>());

            foreach (var item in storageItems)
            {
                InitializeItem(item);
            }
            return storageItems;
        }
        public static List<ItemObject> GetGuildItems(uint guildId)
        {
            List<ItemObject> storageItems = new List<ItemObject>(GameDbCollection.Instance.Items.Query
                .Join<DBItemStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBIdianStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBGodStone>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Join<DBItemEnchantmentRandomRange>(i => i.ObjectId).LeftJoin(s => s.OwnerItemObjectId)
                .Where(i => i.GuildId).Equal(guildId).Execute().GetObjects().CastObjects<ItemObject>());
            foreach (var item in storageItems)
            {
                InitializeItem(item);
            }

            return storageItems;
        }

        public static void InitializeItem(ItemObject item)
        {
            IEnumerable<DBItemStone> stones;
            DBIdianStone idian = null;
            DBGodStone godStone = null;
            IEnumerable<DBItemEnchantmentRandomRange> randomRanges;
            if (item.DBItem.JoinData.Count == 0)
            {
                stones = GameDbCollection.Instance.ItemStones.FindAll(s => s.OwnerItemObjectId, item.ObjectId);
                idian = GameDbCollection.Instance.ItemIdianStones.Find(i => i.OwnerItemObjectId, item.ObjectId);
                godStone = GameDbCollection.Instance.ItemGodStones.Find(i => i.OwnerItemObjectId, item.ObjectId);
                randomRanges = GameDbCollection.Instance.ItemEnchantmentRandomRanges.FindAll(s => s.OwnerItemObjectId, item.ObjectId);
            }
            else
            {
                stones = item.DBItem.GetJoinDatas<DBItemStone>();
                idian = item.DBItem.GetJoinData<DBIdianStone>();
                godStone = item.DBItem.GetJoinData<DBGodStone>();
                randomRanges = item.DBItem.GetJoinDatas<DBItemEnchantmentRandomRange>();
            }
            foreach (var stone in stones)
            {
                switch (stone.ItemStoneType)
                {
                    case ItemStoneType.Manastone:
                        item.SetManastone(new ItemManastone(stone), stone.Slot);
                        break;
                    case ItemStoneType.CompoundStone:
                        item.SetCompoundManastone(new ItemManastone(stone), stone.Slot);
                        break;
                    default:
                        break;
                }
            }
            if (idian != null)
            {
                item.Idianstone = new ItemIdianstone(idian);
                item.Idianstone.SetOwner(item);
            }
            if (godStone != null)
            {
                item.Godstone = new ItemGodstone(godStone);
                item.Godstone.SetOwner(item);
            }
            foreach (var random in randomRanges)
            {
                if (!item.DBItemEnchantmentRandomRanges.ContainsKey(random.StatType))
                    item.DBItemEnchantmentRandomRanges.Add(random.StatType, random);
                else
                    item.DBItemEnchantmentRandomRanges[random.StatType] = random;
            }
            item.CalculateEnchanment();
        }
        public static List<ItemObject> GetStarterItems(uint playerId, PlayerClass playerClass)
        {
            List<ItemObject> starterItems = new List<ItemObject>();
            ItemList items = DataManager.Instance.PlayerInitialInfo[playerClass];
            ItemTemplate template;
            foreach (ItemIdCountPair idcp in items.Items)
            {
                if (!DataManager.Instance.ItemTemplates.Contains(idcp.Id)) continue;
                template = DataManager.Instance.ItemTemplates[idcp.Id];
                var itemObjects = ItemFactory.CreateItem(playerId, template, idcp.Count);
                foreach (var item in itemObjects)
                {
                    EquipmentSlot slot = EquipmentSlot.None;
                    if (template.EquipmentSlots != EquipmentSlot.None)
                    {
                        slot = template.EquipmentSlots;
                        if (template.EquipmentSlots.IsSymmetricSlot() && !template.IsTwoHandWeapon)
                            slot = EquipmentSlot.MainHand;
                    }
                    else
                        slot = EquipmentSlot.None;

                    item.EquipSlot = slot;

                    starterItems.Add(item);
                }
            }
            return starterItems;
        }
        public static List<ItemObject> GetJumpingItems(uint playerId, JumpingPlayer template)
        {
            List<ItemObject> starterItems = GetStarterItems(playerId, template.Class.GetStarterClass());
            JumpingItem jumpingItem;
            ItemTemplate itemTemplate;
            if (template.ItemSet1 != null)
                foreach (var itemSet in template.ItemSet1)
                {
                    jumpingItem = DataManager.Instance.JumpingItems[itemSet];
                    if (jumpingItem != null)
                    {
                        foreach (var item in jumpingItem.ItemExpansions)
                        {
                            ItemInit(item);
                        }
                    }
                }
            if (template.ItemSet2 != null)
                foreach (var itemSet in template.ItemSet2)
                {
                    jumpingItem = DataManager.Instance.JumpingItems[itemSet];
                    if (jumpingItem != null)
                    {
                        foreach (var item in jumpingItem.ItemExpansions)
                        {
                            ItemInit(item);
                        }
                    }
                }
            if (template.ItemSet3 != null)
                foreach (var itemSet in template.ItemSet3)
                {
                    jumpingItem = DataManager.Instance.JumpingItems[itemSet];
                    if (jumpingItem != null)
                    {
                        foreach (var item in jumpingItem.ItemExpansions)
                        {
                            ItemInit(item);
                        }
                    }
                }
            return starterItems;
            bool ItemInit(ItemExpansion itemExpansion)
            {
                if (!DataManager.Instance.ItemTemplates.Contains(itemExpansion.ItemName)) return false;
                itemTemplate = DataManager.Instance.ItemTemplates[itemExpansion.ItemName];
                var itemObjects = ItemFactory.CreateItem(playerId, itemTemplate, itemExpansion.ItemCount);
                foreach (var itemObject in itemObjects)
                {
                    starterItems.Add(itemObject);
                }
                return true;
            }
        }

        public static void SendWarehouseContents(PlayerObject player, params StorageType[] storageTypes)
        {
            Storage storage;
            foreach (var storageType in storageTypes)
            {
                if (storageType.IsCube() || storageType.IsMailbox() || storageType.IsBroker()) continue;
                storage = player.GetStorage(storageType);
                for (int i = 0; i < storage.Count / 10 + 1; i++)
                {
                    player.SendPacket(new SP_WarehouseContents(storage, storage.Items.Skip(i * 10).Take(10), i == 0));
                }
            }
        }

        public static void SendFullWarehouseContents(PlayerObject player)
        {
            SendWarehouseContents(player, (StorageType[])Enum.GetValues(typeof(StorageType)));
        }

        public static void AddKinah(PlayerObject player, long count, ItemUpdateType increaseKinahType = ItemUpdateType.IncreaseKinahCollect)
        {
            player.Inventory.AddKinah(count, increaseKinahType);
        }

        public static void AddNewItem(PlayerObject player, int itemId, long count = 1, string creatorName = null, byte enchantmentLvl = 0, NewItemType newItemType = NewItemType.Collect)
        {
            if (!DataManager.Instance.ItemTemplates.Contains(itemId)) return;

            var template = DataManager.Instance.ItemTemplates[itemId];

            AddNewItem(player, template, count, creatorName, enchantmentLvl, newItemType);
        }
        public static void AddNewItem(PlayerObject player, string itemName, long count = 1, string creatorName = null, byte enchantmentLvl = 0, NewItemType newItemType = NewItemType.Collect, ItemUpdateType updateType = ItemUpdateType.IncreaseCollect)
        {
            if (!DataManager.Instance.ItemTemplates.Contains(itemName)) return;

            var template = DataManager.Instance.ItemTemplates[itemName];

            AddNewItem(player, template, count, creatorName, enchantmentLvl, newItemType, updateType);
        }

        public static bool DecreasedItem(PlayerObject player, int itemId, long count = 1, ItemUpdateType updateType = ItemUpdateType.DecreaseUse)
        {
            return DecreasedItem(player, player.Inventory.GetItem(itemId), count, updateType);
        }
        public static bool DecreasedItem(PlayerObject player, uint itemObjectId, long count = 1, ItemUpdateType updateType = ItemUpdateType.DecreaseUse)
        {
            return DecreasedItem(player, player.Inventory.GetItem(itemObjectId), count, updateType);
        }
        public static bool DecreasedItem(PlayerObject player, Regex regex, long count = 1, ItemUpdateType updateType = ItemUpdateType.DecreaseUse)
        {
            return DecreasedItem(player, player.Inventory.GetItem(regex), count, updateType);
        }
        public static bool DecreasedItem(PlayerObject player, ItemObject item, long count = 1, ItemUpdateType updateType = ItemUpdateType.DecreaseUse)
        {
            if (item != null && item.Count >= count)
            {
                item.Count -= count;
                if (item.Count > 0)
                    UpdateItem(player, item, updateType);
                else
                    DeleteItem(player, item.ObjectId, updateType.GetRemoveType());
                return true;
            }
            return false;
        }
        public static bool IncreaseItem(PlayerObject player, uint itemObjectId, long count = 1, ItemUpdateType updateType = ItemUpdateType.IncreaseCollect)
        {
            return IncreaseItem(player, player.Inventory.GetItem(itemObjectId), count, updateType);
        }
        public static bool IncreaseItem(PlayerObject player, ItemObject item, long count = 1, ItemUpdateType updateType = ItemUpdateType.IncreaseCollect)
        {
            if (item != null && item.Count >= count)
            {
                item.Count += count;
                UpdateItem(player, item, updateType);
            }
            return false;
        }
        public static ItemObject RemoveItem(PlayerObject player, int itemId, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            return RemoveItem(player, player.Inventory.GetItem(itemId)?.ObjectId ?? 0, removeType);
        }
        /// <summary>
        /// Remove item from inventory but don't databaase
        /// </summary>
        /// <param name="player"></param>
        /// <param name="itemObjectId"></param>
        /// <param name="removeType"></param>
        /// <returns></returns>
        public static ItemObject RemoveItem(PlayerObject player, uint itemObjectId, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            return player.Inventory.Remove(itemObjectId, removeType);
        }
        /// <summary>
        /// Delete from database and inventory
        /// </summary>
        /// <param name="player"></param>
        /// <param name="itemObjectId"></param>
        /// <param name="removeType"></param>
        /// <returns>Successfull</returns>
        public static bool DeleteItem(PlayerObject player, uint itemObjectId, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            return player.Inventory.Delete(itemObjectId, removeType);
        }
        public static ItemObject UpdateItem(PlayerObject player, uint itemObjectId, ItemUpdateType updateType = ItemUpdateType.Put)
        {
            return player?.Inventory.Update(itemObjectId, updateType) ?? null;
        }

        public static ItemObject UpdateItem(PlayerObject player, ItemObject item, ItemUpdateType updateType = ItemUpdateType.Put)
        {
            return player?.Inventory.Update(item, updateType) ?? null;
        }

        public static void RemoveItems(PlayerObject player, int itemId, long count = long.MaxValue, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            RemoveItems(player, player.Inventory.GetItems(itemId), count, removeType, out _);
        }
        public static void RemoveItems(PlayerObject player, int itemId, out IEnumerable<ItemObject> removedItems, long count = long.MaxValue, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            RemoveItems(player, player.Inventory.GetItems(itemId), count, removeType, out removedItems);
        }
        public static void RemoveItems(PlayerObject player, string itemName, long count = long.MaxValue, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            RemoveItems(player, player.Inventory.GetItems(itemName), count, removeType, out _);
        }
        public static void RemoveItems(PlayerObject player, string itemName, out IEnumerable<ItemObject> removedItems, long count = long.MaxValue, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            RemoveItems(player, player.Inventory.GetItems(itemName), count, removeType, out removedItems);
        }
        static bool RemoveItems(PlayerObject player, IEnumerable<ItemObject> items, long count, ItemRemoveType removeType, out IEnumerable<ItemObject> removedItems)
        {
            var removedItemObjets = new List<ItemObject>();
            foreach (var item in items)
            {
                if (count < item.Count)
                {
                    item.Count -= count;
                    UpdateItem(player, item.ObjectId, ItemUpdateType.DecreaseUse);
                    break;
                }
                else
                {
                    count -= item.Count;
                    RemoveItem(player, item.ObjectId, removeType);
                    removedItemObjets.Add(item);
                }
            }
            removedItems = removedItemObjets;
            return count > 0;
        }
        public static void DeleteItems(PlayerObject player, int itemId, long count = long.MaxValue, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            DeleteItems(player, player.Inventory.GetItems(itemId), count, removeType, out _);
        }
        public static void DeleteItems(PlayerObject player, int itemId, out IEnumerable<ItemObject> removedItems, long count = long.MaxValue, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            DeleteItems(player, player.Inventory.GetItems(itemId), count, removeType, out removedItems);
        }
        public static void DeleteItems(PlayerObject player, string itemName, long count = long.MaxValue, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            DeleteItems(player, player.Inventory.GetItems(itemName), count, removeType, out _);
        }
        public static void DeleteItems(PlayerObject player, string itemName, out IEnumerable<ItemObject> removedItems, long count = long.MaxValue, ItemRemoveType removeType = ItemRemoveType.QuestReward)
        {
            DeleteItems(player, player.Inventory.GetItems(itemName), count, removeType, out removedItems);
        }
        static bool DeleteItems(PlayerObject player, IEnumerable<ItemObject> items, long count, ItemRemoveType removeType, out IEnumerable<ItemObject> deletedItems)
        {
            var removedItemObjets = new List<ItemObject>();
            foreach (var item in items)
            {
                if (count < item.Count)
                {
                    item.Count -= count;
                    UpdateItem(player, item.ObjectId, ItemUpdateType.DecreaseUse);
                    break;
                }
                else
                {
                    count -= item.Count;
                    DeleteItem(player, item.ObjectId, removeType);
                    removedItemObjets.Add(item);
                }
            }
            deletedItems = removedItemObjets;
            return count > 0;
        }
        public static bool RemoveKinah(PlayerObject player, long count, ItemUpdateType decreaseKinahType = ItemUpdateType.DecreaseKinahBuy)
        {
            return player.Inventory.RemoveKinah(count, decreaseKinahType);
        }

        static void AddNewItem(PlayerObject player, ItemTemplate template, long count, string creatorName, byte enchantmentLvl, NewItemType newItemType = NewItemType.Collect, ItemUpdateType updateType = ItemUpdateType.IncreaseCollect)
        {
            player.Inventory.Add(template, count, creatorName, enchantmentLvl, newItemType, updateType);
        }
    }
}
