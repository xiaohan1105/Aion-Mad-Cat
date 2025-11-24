using GameWorldServer.Database.Model;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.ItemStones;
using GameWorldServer.Model.AionObject.Items.Templates;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Items.Factories
{
    public class ItemFactory
    {
        public static ItemObject CreateSingleItem(uint playerId, ItemTemplate template, long count, string creatorName = null, StorageType storageType = StorageType.Cube)
        {
            return CreateItem(playerId, template, count, creatorName, 0, storageType, true).ElementAt(0);
        }
        /// <summary>
        /// Create a new item from the source item with a new objectId
        /// </summary>
        /// <param name="playerId">The new item owner</param>
        /// <param name="sourceItem">Source item</param>
        /// <returns>The new Item</returns>
        public static ItemObject CreateCopyItem(uint playerId, ItemObject sourceItem)
        {
            ItemObject result = new ItemObject(sourceItem.DBItem.Clone() as DBItem);

            result.DBItem.ObjectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Items);
            result.DBItem.PlayerId = playerId;

            CopyItemInfos(sourceItem, ref result);

            result.CalculateEnchanment();

            return result;
        }
        public static IEnumerable<ItemObject> CreateItem(uint playerId, ItemTemplate template, long count, string creatorName = null, byte enchantmentLvl = 0, StorageType storageType = StorageType.Cube, bool single = false)
        {
            List<ItemObject> items = new List<ItemObject>();
            if (template.IsKinah)
            {
                items.Add(new ItemObject((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Items), playerId, template, count, storageType, creatorName, enchantmentLvl));
                return items;
            }
            ItemObject itemObject;

            long stackCount = template.IsStackable ? (count / template.MaxStackCount + 1) : count;

            if (template.IsStackable && count % template.MaxStackCount == 0) stackCount--;

            long localCount = count;
            for (int i = 0; i < stackCount; i++)
            {
                itemObject = new ItemObject((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Items), playerId, template, count > template.MaxStackCount ? template.MaxStackCount : localCount, storageType, creatorName, enchantmentLvl);
                
                if (template.CustomSet != null)
                {
                    InitializeCustomSet(ref itemObject);
                }

                if (enchantmentLvl > 0)
                    itemObject.CalculateEnchanment();
                items.Add(itemObject);
                if (single) break;
                localCount -= template.MaxStackCount;
            }
            return items;
        }

        private static void InitializeCustomSet(ref ItemObject itemObject)
        {
            var setTemaplte = itemObject.Template.CustomSet;

            if (setTemaplte.CustomEnchantValue != 0)
            {
                if (itemObject.Template.Authorizenable)
                    itemObject.AuthorizeLevel = setTemaplte.CustomEnchantValue;
                if (itemObject.Template.Enchantable)
                    itemObject.EnchantLevel = setTemaplte.CustomEnchantValue;
            }

            if (setTemaplte.CustomOptionSlot1Template != null)
                itemObject.SetManastone(new ItemManastone(itemObject, setTemaplte.CustomOptionSlot1Template, 0), 0);
            if (setTemaplte.CustomOptionSlot2Template != null)
                itemObject.SetManastone(new ItemManastone(itemObject, setTemaplte.CustomOptionSlot2Template, 1), 1);
            if (setTemaplte.CustomOptionSlot3Template != null)
                itemObject.SetManastone(new ItemManastone(itemObject, setTemaplte.CustomOptionSlot3Template, 2), 2);
            if (setTemaplte.CustomOptionSlot4Template != null)
                itemObject.SetManastone(new ItemManastone(itemObject, setTemaplte.CustomOptionSlot4Template, 3), 3);
            if (setTemaplte.CustomOptionSlot5Template != null)
                itemObject.SetManastone(new ItemManastone(itemObject, setTemaplte.CustomOptionSlot5Template, 4), 4);
            if (setTemaplte.CustomOptionSlot6Template != null)
                itemObject.SetManastone(new ItemManastone(itemObject, setTemaplte.CustomOptionSlot6Template, 5), 5);
        }

        private static void CopyItemInfos(ItemObject sourceItem, ref ItemObject copyItemObject)
        {
            copyItemObject.AuthorizeLevel = sourceItem.AuthorizeLevel;
            copyItemObject.Color = sourceItem.Color;
            copyItemObject.ColorExpires = sourceItem.ColorExpires;
            copyItemObject.Count = sourceItem.Count;
            copyItemObject.EnchantLevel = sourceItem.EnchantLevel;
            copyItemObject.EquipSlot = sourceItem.EquipSlot;
            copyItemObject.ExpireTime = sourceItem.ExpireTime;

            copyItemObject.Godstone = sourceItem.Godstone;
            if (copyItemObject.Godstone != null)
            {
                copyItemObject.Godstone.DBGodStone.OwnerItemObjectId = copyItemObject.ObjectId;
            }
            copyItemObject.Idianstone = sourceItem.Idianstone;
            if (copyItemObject.Idianstone != null)
            {
                copyItemObject.Idianstone.DBIdianStone.OwnerItemObjectId = copyItemObject.ObjectId;
            }

            foreach (var item in sourceItem.DBItemEnchantmentRandomRanges)
            {
                item.Value.OwnerItemObjectId = copyItemObject.ObjectId;//TODO Save
                copyItemObject.DBItemEnchantmentRandomRanges.Add(item.Key, item.Value);
            }

            copyItemObject.GuildId = sourceItem.GuildId;

            foreach (var manastone in sourceItem.Manastones)
            {
                if (manastone != null)
                {
                    copyItemObject.SetManastone(manastone, manastone.Slot);
                    manastone.DBItemStone.OwnerItemObjectId = copyItemObject.ObjectId;//TODO Save
                }
            }
            if (sourceItem.HasCompound)
            {
                foreach (var manastone in sourceItem.CompoundManastones)
                {
                    if (manastone != null)
                    {
                        copyItemObject.SetCompoundManastone(manastone, manastone.Slot);
                        manastone.DBItemStone.OwnerItemObjectId = copyItemObject.ObjectId;//TODO Save
                    }
                }
            }

            copyItemObject.MaxEnchantBonus = sourceItem.MaxEnchantBonus;
            copyItemObject.ModelId = sourceItem.ModelId;
            copyItemObject.OptionSlotBonus = sourceItem.OptionSlotBonus;
            copyItemObject.SoulBound = sourceItem.SoulBound;
        }
    }
}
