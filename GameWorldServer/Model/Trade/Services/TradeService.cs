using Common.Utilities.Patterns;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Trade.Templates;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GameWorldServer.Model.Trade.Services
{
    public sealed class TradeService : Singleton<TradeService>
    {
        #region Variables
        private ConcurrentDictionary<uint, ItemObject> m_repurchaseItems = new ConcurrentDictionary<uint, ItemObject>();
        #endregion
        public static bool PerformBuyFromShop(PlayerObject player, NpcObject seller, TradeList tradeList)
        {
            var template = seller.NpcTemplate;

            List<NpcGoodsList> npcGoodsLists = new List<NpcGoodsList>();
            int buyRate = 0;

            if (template.TradeInfo != null)
            {
                var tradeInfo = template.TradeInfo;

                buyRate = (int)tradeInfo.BuyPriceRate;
                foreach (var tab in tradeInfo.TabInfos)
                {
                    if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                    {
                        npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                    }
                }
            }
            if (template.AbyssTradeInfo != null)
            {
                var tradeInfo = template.AbyssTradeInfo;

                buyRate = (int)tradeInfo.BuyPriceRate;
                foreach (var tab in tradeInfo.TabInfos)
                {
                    if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                    {
                        npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                    }
                }
            }
            if (template.ExtraCurrencyTradeInfo != null)
            {
                var tradeInfo = template.ExtraCurrencyTradeInfo;

                buyRate = (int)tradeInfo.BuyPriceRate;
                foreach (var tab in tradeInfo.TabInfos)
                {
                    if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                    {
                        npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                    }
                }
            }

            tradeList.CalculateRequiredKinah(player.Race, buyRate);

            foreach (var item in tradeList.TradeItems)
            {
                ItemService.AddNewItem(player, item.ItemId, item.Count, null, 0, NewItemType.Buy);
            }

            ItemService.RemoveKinah(player, tradeList.RequiredKinah);
            return true;
        }
        public static void PerformSellToShop(PlayerObject player, TradeList tradeList)
        {
            long kinah = 0;

            ItemObject item;
            foreach (var tradeItem in tradeList.TradeItems)
            {
                if (!tradeItem.Template.CanSellToNpc)
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_BUY_SELL_ITEM_CAN_NOT_BE_SELLED_TO_NPC(tradeItem.Template.Description.AionId));
                    return;
                }
                var price = PricesService.Instance.GetPrice(player.Race, tradeItem.Template.Price) * tradeItem.Count;
                if (price == 0) price = 1;

                if (!tradeItem.Template.IsStackable && (item = ItemService.RemoveItem(player, tradeItem.ItemId, ItemRemoveType.Sell)) != null)
                {
                    kinah += price;
                    Instance.m_repurchaseItems.TryAdd(item.ObjectId, item);
                }
                else if (ItemService.DecreasedItem(player, tradeItem.ItemId, tradeItem.Count))
                {
                    kinah += price;
                }
            }
            ItemService.AddKinah(player, kinah, ItemUpdateType.IncreaseKinahSell);
        }
        public static void RepurchaseFromShop(PlayerObject player, TradeList tradeList)
        {
            foreach (var tradeItem in tradeList.TradeItems)
            {

            }
        }
        public static bool PerformBuyFromTokenShop(PlayerObject player, NpcObject seller, TradeList tradeList)
        {
            var template = seller.NpcTemplate;

            List<NpcGoodsList> npcGoodsLists = new List<NpcGoodsList>();
            int sellRate = 0;

            if (template.TradeInfo != null)
            {
                var tradeInfo = template.TradeInfo;

                sellRate = (int)tradeInfo.BuyPriceRate;
                foreach (var tab in tradeInfo.TabInfos)
                {
                    if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                    {
                        npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                    }
                }
            }
            if (template.AbyssTradeInfo != null)
            {
                var tradeInfo = template.AbyssTradeInfo;

                sellRate = (int)tradeInfo.BuyPriceRate;
                foreach (var tab in tradeInfo.TabInfos)
                {
                    if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                    {
                        npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                    }
                }
            }
            if (template.ExtraCurrencyTradeInfo != null)
            {
                var tradeInfo = template.ExtraCurrencyTradeInfo;

                sellRate = (int)tradeInfo.BuyPriceRate;
                foreach (var tab in tradeInfo.TabInfos)
                {
                    if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                    {
                        npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                    }
                }
            }

            tradeList.CalculateExtraCurrencyItems();

            foreach (var item in tradeList.TradeItems)
            {
                ItemService.AddNewItem(player, item.ItemId, item.Count, null, 0, NewItemType.Buy);
            }

            foreach (var item in tradeList.ExtraCurrencyItems)
            {
                ItemService.DeleteItems(player, item.ItemId, item.Count, ItemRemoveType.Sell);
            }

            return true;
        }
    }
}
