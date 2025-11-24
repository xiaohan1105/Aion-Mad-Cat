using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Factories;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace GameWorldServer.Model.AionObject.Items.Containers
{
    public class Storage
    {
        #region Variables
        public readonly static int KinahId = 182400001;

        protected ushort m_size;
        protected byte m_cubeLevel;
        protected PlayerObject m_owner;
        protected StorageType m_storageType;
        protected ConcurrentDictionary<uint, ItemObject> m_items;
        protected ConcurrentBag<ItemObject> m_removedItems;
        #endregion
        #region Properties
        public StorageType StorageType => m_storageType;
        public virtual ushort Size => m_size;
        public virtual bool IsFull => Count >= Size;
        public virtual int Count => m_items.Count;
        public virtual byte CubeLevel { get => m_cubeLevel; set => m_cubeLevel = value; }
        public ICollection<ItemObject> Items => m_items.Values;
        public ConcurrentBag<ItemObject> RemovedItems => m_removedItems;
        public virtual long Kinah => LookupItem(KinahId)?.Count ?? 0;
        /// <summary>
        /// Only for non stackable items
        /// </summary>
        public short LookupFreeSlot => LookupSlotFor(0, out _);
        public short LookupExtraFreeSlot => LookupExtraSlotFor(0, out _);
        #endregion
        public Storage(PlayerObject owner, StorageType storageType, byte cubeLevel = 0)
        {
            m_owner = owner;
            m_storageType = storageType;
            m_cubeLevel = cubeLevel;
            m_items = new ConcurrentDictionary<uint, ItemObject>();
            m_removedItems = new ConcurrentBag<ItemObject>();
        }
        public ItemObject this[uint objectId] => Contains(objectId) ? m_items[objectId] : null;
        public bool Contains(uint objectId) => m_items.ContainsKey(objectId);
        public virtual bool Add(ItemTemplate itemTemplate, long count, string creatorName, byte enchantmentLvl, NewItemType newItemType, ItemUpdateType updateType)
        {
            return Add(ItemFactory.CreateItem(m_owner.ObjectId, itemTemplate, count, creatorName, enchantmentLvl, m_storageType), newItemType, updateType);
        }
        public virtual bool Add(ItemObject item, NewItemType newItemType, ItemUpdateType updateType = ItemUpdateType.IncreaseMerge)
        {
            return Add(new ItemObject[] { item }, newItemType, updateType);
        }
        public virtual bool Add(IEnumerable<ItemObject> items, NewItemType newItemType, ItemUpdateType updateType = ItemUpdateType.IncreaseMerge)
        {
            var newItems = new List<ItemObject>();
            IEnumerable<ItemObject> existItems;
            foreach (var item in items)
            {
                if (IsFull) return false;
                item.DBItem.PlayerId = m_owner.ObjectId;
                item.StorageType = m_storageType;
                existItems = GetItems(item.TemplateId);
                foreach (var existItem in existItems)
                {
                    if (item.Template.MaxStackCount > 1)
                    {
                        if (existItem.IsStackCountFull) continue;
                        if (existItem.Count + item.Count > item.Template.MaxStackCount)
                        {
                            existItem.Count = item.Template.MaxStackCount;
                            m_owner.PlayerController.OnUpdateItem(existItem, updateType, m_storageType);
                            item.Count -= item.Template.MaxStackCount;
                        }
                        else if (item.Count > 0)
                        {
                            existItem.Count += item.Count;
                            m_owner.PlayerController.OnUpdateItem(existItem, updateType, m_storageType);
                            item.Count = 0;
                        }
                    }
                }
                if (item.Count > 0)
                {
                    m_items.TryAdd(item.ObjectId, item);
                    newItems.Add(item);
                }
            }
            if (newItems.Count > 0)
                m_owner.PlayerController.OnNewItems(newItems, newItemType, m_storageType);
            return true;
        }
        public virtual bool AddKinah(long count, ItemUpdateType increaseKinahType)
        {
            if (Kinah + count > long.MaxValue) return false;

            var itemTemplate = DataManager.Instance.ItemTemplates[KinahId];
            ItemObject existItem = LookupItem(itemTemplate.Id);

            if (existItem == null)
            {
                existItem = ItemFactory.CreateSingleItem(m_owner.ObjectId, itemTemplate, count, null, m_storageType);
                m_items.TryAdd(existItem.ObjectId, existItem);
                m_owner.PlayerController.OnNewItem(existItem, NewItemType.Collect, m_storageType);
            }
            else
            {
                existItem.Count += count;
                m_owner.PlayerController.OnUpdateItem(existItem, increaseKinahType, m_storageType);
            }
            return true;
        }
        public bool Enqueue(ItemObject item)
        {
            return m_items.TryAdd(item.ObjectId, item);
        }
        public virtual ItemObject Remove(uint itemObjectId, ItemRemoveType removeType)
        {
            ItemObject removedItem;
            m_items.TryRemove(itemObjectId, out removedItem);

            if (removedItem != null)
            {
                m_owner.PlayerController.OnRemoveItem(removedItem, removeType, m_storageType);
            }

            return removedItem;
        }
        public virtual bool Delete(uint itemObjectId, ItemRemoveType removeType)
        {
            return Delete(itemObjectId, removeType, out _);
        }
        public virtual bool Delete(uint itemObjectId, ItemRemoveType removeType, out ItemObject removedItem)
        {
            removedItem = Remove(itemObjectId, removeType);
            if (removedItem != null)
            {
                m_removedItems.Add(removedItem);
                return true;
            }
            return false;
        }
        public ItemObject Peek(uint itemObjectId)
        {
            ItemObject removedItem;
            m_items.TryRemove(itemObjectId, out removedItem);
            return removedItem;
        }
        public virtual ItemObject Update(uint itemObjectId, ItemUpdateType increaseType)
        {
            if (!Contains(itemObjectId)) return null;
            return Update(m_items[itemObjectId], increaseType);
        }
        public virtual ItemObject Update(ItemObject updatedItem, ItemUpdateType increaseType)
        {
            m_owner.PlayerController.OnUpdateItem(updatedItem, increaseType, m_storageType);

            return updatedItem;
        }
        public virtual bool RemoveKinah(long count, ItemUpdateType increaseKinahType)
        {
            if (Kinah < count) return false;

            var itemTemplate = DataManager.Instance.ItemTemplates[KinahId];
            ItemObject existItem = LookupItem(itemTemplate.Id);

            if (existItem == null) existItem = ItemFactory.CreateSingleItem(m_owner.ObjectId, itemTemplate, count, null, m_storageType);

            existItem.Count -= count;
            m_owner.PlayerController.OnUpdateItem(existItem, increaseKinahType, m_storageType);

            return true;
        }
        public long GetCount(string itemName)
        {
            if (itemName == string.Empty) return 0;
            return m_items.Values.Where(i => i.Name == itemName).Select(i => i.Count).Sum();
        }
        public long GetCount(int itemId)
        {
            if (itemId == 0) return 0;
            return m_items.Values.Where(i => i.TemplateId == itemId).Select(i => i.Count).Sum();
        }
        public ItemObject GetItem(uint objectId)
        {
            return m_items.ContainsKey(objectId) ? m_items[objectId] : null;
        }
        public ItemObject GetItem(Regex regex)
        {
            return m_items.Values.FirstOrDefault(i => regex.IsMatch(i.Name) && !i.Equiped);
        }
        public ItemObject GetItem(string itemName)
        {
            return m_items.Values.FirstOrDefault(i => i.Name == itemName && !i.Equiped);
        }
        public IEnumerable<ItemObject> GetItems(string itemName)
        {
            return m_items.Values.Where(i => i.Name == itemName && !i.Equiped);
        }
        public IEnumerable<ItemObject> GetEquipedItems()
        {
            return m_items.Values.Where(i => i.Equiped);
        }
        public IEnumerable<ItemObject> GetEquipedItems(string itemName)
        {
            return m_items.Values.Where(i => i.Name == itemName && i.Equiped);
        }
        public IEnumerable<ItemObject> GetItems(int itemId)
        {
            return m_items.Values.Where(i => i.TemplateId == itemId && !i.Equiped);
        }
        public ItemObject GetItem(int itemId)
        {
            return m_items.Values.FirstOrDefault(i => i.TemplateId == itemId && !i.Equiped);
        }
        public IEnumerable<ItemObject> GetEquipedItems(int itemId)
        {
            return m_items.Values.Where(i => i.TemplateId == itemId && i.Equiped);
        }
        protected short LookupExtraSlotFor(int itemId, out ItemObject item)
        {
            return LookupSlotFor(itemId, out item, 2);
        }
        protected short LookupSlotFor(int itemId, out ItemObject item, byte inventoryId = 1)
        {
            // 1. Try to find an existing item in storage.
            item = m_items.Values.FirstOrDefault(i => i.TemplateId == itemId && !i.Equiped && !i.Template.IsKinah && i.Template.ExtraInventory == inventoryId);
            if (item != null && item.Count < item.Template.MaxStackCount)
                return item.Slot;
            // 2. If none, seek a free slot
            for (short i = 0; i < Size; i++)
            {
                item = m_items.Values.FirstOrDefault(it => it.Slot == i && !it.Equiped && !it.Template.IsKinah && it.Template.ExtraInventory == inventoryId);
                if (item == null) return i;
            }
            return -1;
        }
        protected ItemObject LookupItem(int itemId)
        {
            return m_items.Values.FirstOrDefault(i => i.TemplateId == itemId && !i.Equiped);
        }
    }
}
