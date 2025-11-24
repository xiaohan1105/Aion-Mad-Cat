using Common.Database;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Tasks;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Database;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Factories;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Broker.Enums;
using GameWorldServer.Model.Broker.Factories;
using GameWorldServer.Model.Broker.Filters;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Broker.Services
{
    [Startup(StartupType.World)]
    public class BrokerService : Singleton<BrokerService>, IStartup
    {
        #region Variables
        protected ConcurrentDictionary<uint, BrokerItem> m_items;
        protected ConcurrentDictionary<uint, BrokerItem> m_selledItems;
        protected ConcurrentDictionary<uint, BrokerItem> m_canceledItems;
        protected ConcurrentDictionary<uint, BrokerPlayer> m_shoppers;
        protected Dictionary<Type, ABrokerItemFilter> m_filters;
        protected SimpleTask m_storeTask;
        #endregion
        public BrokerService()
        {
            m_items = new ConcurrentDictionary<uint, BrokerItem>();
            m_selledItems = new ConcurrentDictionary<uint, BrokerItem>();
            m_canceledItems = new ConcurrentDictionary<uint, BrokerItem>();
            m_shoppers = new ConcurrentDictionary<uint, BrokerPlayer>();
            m_filters = new Dictionary<Type, ABrokerItemFilter>();
            m_storeTask = ThreadPoolManager.ScheduleLong($"Broker store task", () => StoreItems(), 1000, 1000 * 60 * 60, false);
        }
        public void Initialize()
        {
            var items = GameDbCollection.Instance.BrokerItems.Query.Join<DBItem>(i => i.ItemObjectId).InnerJoin(b => b.ObjectId).Execute().GetObjects();
            foreach (var item in items)
            {
                if (item.IsSelled || item.IsSold)
                {
                    BrokerItem bItem;
                    m_selledItems.TryAdd(item.ItemObjectId, bItem = new BrokerItem(item, item.GetJoinData<DBItem>()));
                    if (bItem.IsSold)
                    {
                        bItem.DBBrokerItem.PersistentState = PersistentState.Deleted;
                        bItem.SourceItem.DBItem.PersistentState = PersistentState.Deleted;
                    }
                    if (item.Count > 0) m_items.TryAdd(item.ItemObjectId, bItem);
                }
                else
                    m_items.TryAdd(item.ItemObjectId, new BrokerItem(item, item.GetJoinData<DBItem>()));
            }
            Type filterType;
            foreach (BrokerItemMask mask in Enum.GetValues(typeof(BrokerItemMask)))
            {
                filterType = mask.GetFilterType();
                if (!m_filters.ContainsKey(filterType))
                    m_filters.Add(filterType, (ABrokerItemFilter)Activator.CreateInstance(filterType));
            }
            m_storeTask.Activate();
        }
        public void StoreItems()
        {
            GameDbCollection.Instance.Items.SaveObjects(m_items.Values.Select(i => i.SourceItem.DBItem));
            GameDbCollection.Instance.Items.SaveObjects(m_selledItems.Values.Select(i => i.SourceItem.DBItem));

            GameDbCollection.Instance.BrokerItems.SaveObjects(m_selledItems.Values.Select(i => i.DBBrokerItem));
            GameDbCollection.Instance.BrokerItems.SaveObjects(m_items.Values.Select(i => i.DBBrokerItem));
            GameDbCollection.Instance.BrokerItems.SaveObjects(m_canceledItems.Values.Select(i => i.DBBrokerItem));

            m_canceledItems.Clear();

            foreach (var item in m_selledItems)
            {
                if (item.Value.IsSold)
                {
                    m_selledItems.TryRemove(item.Key, out _);
                }
            }
        }
        public void ShowRequstedItems(PlayerObject player, BrokerItemMask mask, short page, BrokerSortType sortType, List<int> items = null)
        {
            var brokerPlayer = GetBrokerPlayer(player);

            brokerPlayer.Mask = mask;
            brokerPlayer.SortType = sortType;
            brokerPlayer.Page = page;
            brokerPlayer.SearchItems = items;
            brokerPlayer.Items = GetItemByMask(player, mask, items);
            brokerPlayer.Sort();
            brokerPlayer.Count = brokerPlayer.Items.Count;
            brokerPlayer.Items = GetRequestedPage(brokerPlayer);
            player.PlayerController.ShowRequstedBrokerItems(brokerPlayer);
        }
        public void ShowAddItemDialog(PlayerObject player, uint itemObjId)
        {
            var item = player.Inventory[itemObjId];
            var items = m_items.Where(i => i.Value.SourceItem.TemplateId == item.TemplateId);
            int count = items.Count();
            long avgPrice = 0, minPrice = 0, maxPrice = 0;
            if (count > 0)
            {
                avgPrice = items.Sum(i => i.Value.Price * i.Value.Count) / count;
                minPrice = items.Min(i => i.Value.Price * i.Value.Count);
                maxPrice = items.Max(i => i.Value.Price * i.Value.Count);
            }
            player.PlayerController.ShowAddItemDialog(itemObjId, avgPrice, minPrice, maxPrice);
        }
        public void RegisterItem(PlayerObject player, uint itemObjId, long price, long count, bool partSale)
        {
            int itemsCount = GetRegistedItemsCount(player);

            if (itemsCount >= 15)
            {
                player.PlayerController.DisplayBrokerMessage(BrokerMessage.NoSpaceAvaiable);
                return;
            }

            var item = player.Inventory[itemObjId];
            if (item == null)
            {
                player.PlayerController.DisplayBrokerMessage(BrokerMessage.CanNotRegisterItem);
                return;
            }

            bool isRegFreeLvl2 = itemsCount <= 9;
            long registrationCommition = (long)Math.Round(price * (isRegFreeLvl2 ? .02f : .04f));

            if (registrationCommition < 10) registrationCommition = 10;

            if (!ItemService.RemoveKinah(player, registrationCommition))
            {
                player.PlayerController.DisplayBrokerMessage(BrokerMessage.NoEnoughtKinah);
                return;
            }

            ItemObject registedItem;
            if (item.Template.IsStackable && item.Count > count)
            {
                ItemService.DecreasedItem(player, item, count);
                registedItem = ItemFactory.CreateSingleItem(player.ObjectId, item.Template, count, item.CreatorName, StorageType.Broker);
            }
            else
            {
                registedItem = ItemService.RemoveItem(player, itemObjId, ItemRemoveType.Register);
                registedItem.StorageType = StorageType.Broker;
            }

            registedItem.Slot = -1;
            BrokerItem brokerItem;

            if (m_canceledItems.ContainsKey(itemObjId))
            {
                m_canceledItems.TryRemove(itemObjId, out brokerItem);
                brokerItem.DBBrokerItem.PersistentState = PersistentState.UpdateRequired;
            }
            else brokerItem = BrokerFactory.CreateBrokerItem(player, registedItem, count, price, partSale);

            m_items.TryAdd(brokerItem.SourceItem.ObjectId, brokerItem);

            brokerItem.RegistedTime = DateTime.Now;

            player.PlayerController.OnRegistedBrokerItem(brokerItem, itemsCount + 1);
        }
        public void UnregisterItem(PlayerObject player, uint itemObjId)
        {
            BrokerItem item;

            lock (m_items)
            {
                if (m_items.TryRemove(itemObjId, out item))
                {
                    player.Inventory.Add(item.SourceItem, NewItemType.Collect);
                    item.DBBrokerItem.PersistentState = PersistentState.Deleted;
                    m_canceledItems.TryAdd(itemObjId, item);
                    item.RegistedTime = default;
                }
            }
            ShowRegistedItems(player);
        }
        public void BuyItem(PlayerObject player, uint itemObjId, long count)
        {
            if (!m_items.ContainsKey(itemObjId)) return;

            var item = m_items[itemObjId];

            if (item.SellerId == player.ObjectId)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_VENDOR_CAN_NOT_BUY_MY_REGISTER_ITEM);
                return;
            }

            if (item.IsSold)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_VENDOR_SOLD_OUT(item.SourceItem.Template.Description.AionId));
                return;
            }

            long totalPrice = count * item.Price;

            lock (m_items)
            {
                if (item.IsSold)
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_VENDOR_SOLD_OUT(item.SourceItem.Template.Description.AionId));
                    return;
                }
                if (!ItemService.RemoveKinah(player, totalPrice))
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_NOT_ENOUGH_KINA(totalPrice));
                    return;
                }
                ItemObject buyedItem;
                if (item.Count == count)
                {
                    m_items.Remove(itemObjId, out item);
                    buyedItem = ItemFactory.CreateCopyItem(player.ObjectId, item.SourceItem);
                    buyedItem.StorageType = StorageType.Cube;
                    if (buyedItem.ColorExpires.HasValue)
                    {
                        buyedItem.ColorExpires = buyedItem.ColorExpires.Value.Add(DateTime.Now - item.RegistedTime);
                    }
                }
                else
                {
                    buyedItem = ItemFactory.CreateSingleItem(player.ObjectId, item.SourceItem.Template, count, item.SourceItem.CreatorName);
                }

                item.Count -= count;
                item.IsSelled = true;

                if (!m_selledItems.ContainsKey(itemObjId))
                    m_selledItems.TryAdd(itemObjId, item);

                item.SelledCount += count;
                item.SelledTime = DateTime.Now;

                buyedItem.Slot = buyedItem.Template.ExtraInventory == 2 ? player.Inventory.LookupExtraFreeSlot : player.Inventory.LookupFreeSlot;

                player.Inventory.Add(buyedItem, NewItemType.Buy, ItemUpdateType.IncreaseCollect);

                NotifySeller(item);
            }
            var brokerPlayer = GetBrokerPlayer(player);
            ShowRequstedItems(player, brokerPlayer.Mask, brokerPlayer.Page, brokerPlayer.SortType, brokerPlayer.SearchItems);
        }
        public void ShowRegistedItems(PlayerObject player)
        {
            var items = m_items.Where(i => i.Value.SellerId == player.ObjectId).Select(i => i.Value);
            player.PlayerController.ShowRegistedItems(items);
        }
        public void ShowSelledItems(PlayerObject player)
        {
            player.PlayerController.ShowSelledItems(GetSelledItems(player.ObjectId), GetTotalSelledKinah(player.ObjectId));
        }
        public void CollectMoney(PlayerObject player)
        {
            long totalKinah = 0;
            var items = GetSelledItems(player.ObjectId);

            foreach (var item in items)
            {
                if (item.Count == 0)
                {
                    item.DBBrokerItem.PersistentState = PersistentState.Deleted;
                    item.SourceItem.DBItem.PersistentState = PersistentState.Deleted;
                    item.IsSold = true;
                }
                totalKinah += item.TotalSelledLessPrice;

                item.SelledCount = 0;
                item.IsSelled = false;
            }

            ItemService.AddKinah(player, totalKinah, ItemUpdateType.IncreaseKinahSell);

            ShowSelledItems(player);

            player.PlayerController.UnshowSelledIcon();
        }
        public long GetTotalSelledKinah(uint playerId) => m_selledItems.Sum(i => (i.Value.SellerId == playerId && i.Value.IsSelled && !i.Value.IsSold) ? i.Value.TotalSelledLessPrice : 0);
        public IEnumerable<BrokerItem> GetSelledItems(uint playerId) => m_selledItems.Where(i => i.Value.SellerId == playerId && i.Value.IsSelled && !i.Value.IsSold).Select(i => i.Value);
        protected void NotifySeller(BrokerItem item)
        {
            var seller = WorldService.Instance.GetPlayer(item.SellerId);

            if (seller != null)
            {
                seller.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_VENDOR_REGISTER_SOLD_OUT(item.SourceItem.Template.Description.AionId));
                seller.PlayerController.OnSelledItems(GetTotalSelledKinah(seller.ObjectId));
            }
        }
        protected int GetRegistedItemsCount(PlayerObject player) => m_items.Count(i => i.Value.SellerId == player.ObjectId);
        protected BrokerPlayer GetBrokerPlayer(PlayerObject player)
        {
            if (!m_shoppers.ContainsKey(player.ObjectId))
                m_shoppers.TryAdd(player.ObjectId, new BrokerPlayer());
            return m_shoppers[player.ObjectId];
        }
        protected List<BrokerItem> GetRequestedPage(BrokerPlayer brokerPlayer)
        {
            return brokerPlayer.Items.Skip(brokerPlayer.Page * 9).Take(16).ToList();
        }
        protected List<BrokerItem> GetItemByMask(PlayerObject player, BrokerItemMask mask, List<int> items)
        {
            var filter = m_filters[mask.GetFilterType()];

            return m_items.Where(i => 
            i.Value.SellerId != player.ObjectId &&
            i.Value.SourceItem.Template.RacePermitted.Contains(player.Race) && 
            (items?.Contains(i.Value.SourceItem.TemplateId) ?? true) && 
            filter.IsMatches(mask, i.Value.SourceItem.Template)
            ).Select(i => i.Value).ToList();
        }
    }
}
