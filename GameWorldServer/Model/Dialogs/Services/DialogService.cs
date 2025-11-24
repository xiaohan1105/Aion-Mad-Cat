using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Craft.Services;
using GameWorldServer.Model.Dialogs.Templates;
using GameWorldServer.Model.Quests.Services;
using GameWorldServer.Model.Trade.Enums;
using GameWorldServer.Model.Trade.Templates;
using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;
using System.Collections.Generic;

namespace GameWorldServer.Model.Dialogs.Services
{
    public partial class DialogService
    {
        public static void TalkToUser(ACreatureObject creature, PlayerObject player, HyperLink link, int questId = 0)
        {
            short htmlPageId = 0;
            switch (link.Id)
            {
                #region Merchant
                case 2://HACTION_BUY
                    if(creature is NpcObject)
                    {
                        var npcMerchant = (NpcObject)creature;
                        var template = npcMerchant.NpcTemplate;

                        List<NpcGoodsList> npcGoodsLists = new List<NpcGoodsList>();
                        int buyRate = 0, sellRate = 0;

                        switch (template.NpcTradeType)//TODO others
                        {
                            case NpcTradeType.Kinah:
                                if (template.TradeInfo != null)
                                {
                                    var tradeInfo = template.TradeInfo;

                                    buyRate = (int)tradeInfo.BuyPriceRate;
                                    sellRate = (int)tradeInfo.SellPriceRate;
                                    foreach (var tab in tradeInfo.TabInfos)
                                    {
                                        if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                                        {
                                            npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                                        }
                                    }
                                }
                                break;
                            case NpcTradeType.Abyss:
                                if (template.AbyssTradeInfo != null)
                                {
                                    var tradeInfo = template.AbyssTradeInfo;

                                    buyRate = (int)tradeInfo.BuyPriceRate;
                                    sellRate = (int)tradeInfo.SellPriceRate;
                                    foreach (var tab in tradeInfo.TabInfos)
                                    {
                                        if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                                        {
                                            npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                                        }
                                    }
                                }
                                break;
                            case NpcTradeType.Token1:
                                if (template.ExtraCurrencyTradeInfo != null)
                                {
                                    var tradeInfo = template.ExtraCurrencyTradeInfo;

                                    buyRate = (int)tradeInfo.BuyPriceRate;
                                    sellRate = (int)tradeInfo.SellPriceRate;
                                    foreach (var tab in tradeInfo.TabInfos)
                                    {
                                        if (DataManager.Instance.GoodsList.Contains(tab.TabName))
                                        {
                                            npcGoodsLists.Add(DataManager.Instance.GoodsList[tab.TabName]);
                                        }
                                    }
                                }
                                break;
                            default:
                                break;
                        }
                        player.SendPacket(new SP_NpcGoodsLists(npcMerchant, npcGoodsLists, buyRate, sellRate));
                        return;
                    }
                    htmlPageId = 27;//HTML_PAGE_NO_RIGHT
                    break;
                case 3://HACTION_SELL
                    if (creature is NpcObject)
                    {
                        var npcMerchant = (NpcObject)creature;
                        var template = npcMerchant.NpcTemplate;
                        List<NpcGoodsList> npcGoodsLists = new List<NpcGoodsList>();
                        int sellRate = 0;

                        switch (template.NpcTradeType)//TODO others
                        {
                            case NpcTradeType.Kinah:
                                if (template.TradeInfo != null)
                                {
                                    sellRate = (int)template.TradeInfo.SellPriceRate;
                                }
                                break;
                            case NpcTradeType.Abyss:
                                if (template.AbyssTradeInfo != null)
                                {
                                    sellRate = (int)template.AbyssTradeInfo.SellPriceRate;
                                }
                                break;
                            case NpcTradeType.Token1:
                                if (template.ExtraCurrencyTradeInfo != null)
                                {
                                    sellRate = (int)template.ExtraCurrencyTradeInfo.SellPriceRate;
                                }
                                break;
                            default:
                                break;
                        }
                        player.SendPacket(new SP_SellItems(npcMerchant, sellRate, npcGoodsLists));
                        return;
                    }
                    htmlPageId = 27;//HTML_PAGE_NO_RIGHT
                    break;
                case 4://HACTION_OPEN_STIGMA_WINDOW
                    var npcStigma = (NpcObject)creature;
                    int conQuestId = player.Race == Race.PcLight ? 1929 : 2900;
                    if(npcStigma.NpcTemplate.NpcFunctionType == NpcFunctionType.StigmaMaster && player.QuestList.Contains(conQuestId) && player.QuestList[conQuestId].State == QuestState.Succeed)
                    {
                        htmlPageId = 1;//HTML_PAGE_SHOW_STIGMA_WINDOW
                    }
                    else
                    {
                        player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_HOUSING_CANT_OWN_NOT_COMPLETE_QUEST(conQuestId));
                        htmlPageId = 27;//HTML_PAGE_NO_RIGHT
                    }
                    break;
                case 5://HACTION_CREATE_GUILD
                    htmlPageId = 2;//HTML_PAGE_SHOW_CREATE_GUILD_WINDOW
                    break;
                #endregion
                #region Warehouses
                case 25://HACTION_RETRIEVE_CHAR_WAREHOUSE
                    if (creature is NpcObject)
                    {
                        var warehouseNpc = (NpcObject)creature;
                        if(warehouseNpc.NpcTemplate.NpcFunctionType == NpcFunctionType.Warehouse)
                        {
                            player.SendPacket(new SP_ShowDialogWindow(creature, 14));//HTML_PAGE_SHOW_RETRIEVE_CHAR_WAREHOUSE
                            ItemService.SendWarehouseContents(player, StorageType.Warehouse);
                            return;
                        }
                    }
                    break;
                case 26://HACTION_DEPOSIT_CHAR_WAREHOUSE
                    if (creature is NpcObject)
                    {
                        var warehouseNpc = (NpcObject)creature;
                        if (warehouseNpc.NpcTemplate.NpcFunctionType == NpcFunctionType.Warehouse)
                        {
                            player.SendPacket(new SP_ShowDialogWindow(creature, 26));//HTML_PAGE_SHOW_DEPOSIT_CHAR_WAREHOUSE
                            ItemService.SendWarehouseContents(player, StorageType.Warehouse, StorageType.AccountWarehouse);
                            return;
                        }
                    }
                    break;
                case 27://HACTION_RETRIEVE_ACCOUNT_WAREHOUSE
                    if (creature is NpcObject)
                    {
                        var warehouseNpc = (NpcObject)creature;
                        if (warehouseNpc.NpcTemplate.NpcFunctionType == NpcFunctionType.Warehouse)
                        {
                            player.SendPacket(new SP_ShowDialogWindow(creature, 16));//HTML_PAGE_SHOW_RETRIEVE_ACCOUNT_WAREHOUSE
                            ItemService.SendWarehouseContents(player, StorageType.AccountWarehouse);
                            return;
                        }
                    }
                    break;
                case 28://HACTION_DEPOSIT_ACCOUNT_WAREHOUSE
                    if (creature is NpcObject)
                    {
                        var warehouseNpc = (NpcObject)creature;
                        if (warehouseNpc.NpcTemplate.NpcFunctionType == NpcFunctionType.Warehouse)
                        {
                            player.SendPacket(new SP_ShowDialogWindow(creature, 17));//HTML_PAGE_SHOW_DEPOSIT_ACCOUNT_WAREHOUSE
                            ItemService.SendWarehouseContents(player, StorageType.AccountWarehouse);
                            return;
                        }
                    }
                    break;
                #endregion
                case 33://HACTION_OPEN_VENDOR
                    htmlPageId = 13;//HTML_PAGE_SHOW_VENDOR_WINDOW
                    break;
                #region Fly or Teleport
                case 44://HACTION_AIRLINE_SERVICE
                    if (creature is NpcObject)
                    {
                        var npc = (NpcObject)creature;
                        string airlineName = npc.NpcTemplate.AirlinesName;
                        if (airlineName != null && DataManager.Instance.Airlines.Contains(airlineName))
                        {
                            var airline = DataManager.Instance.Airlines[airlineName];
                            player.SendPacket(new SP_Airlines(npc, airline));
                            return;
                        }
                    }
                    break;
                case 104://HACTION_TELEPORT_SIMPLE
                    if (creature is NpcObject)
                    {
                        var npc = (NpcObject)creature;
                    }
                    break;
                #endregion
                #region Combination
                case 45://HACTION_GATHER_SKILL_LEVELUP
                    break;
                case 46://HACTION_COMBINE_SKILL_LEVELUP
                    if (creature is NpcObject)
                    {
                        CraftService.LearnCombineSkillByNpc(player, creature as NpcObject);
                    }
                    break;
                case 58://HACTION_COMBINE_TASK
                    htmlPageId = 28;//select_task
                    break;
                #endregion
                #region Pets
                case 71://HACTION_FUNC_PET_ADOPT
                    player.SendPacket(SP_Pet.CreateTalkWithMerchant());
                    return;
                case 72://HACTION_FUNC_PET_ABANDON
                    player.SendPacket(SP_Pet.CreateTalkWithMinder());
                    return;
                #endregion
                #region Quest dialogs
                case 1002://HACTION_QUEST_ACCEPT_1
                    QuestService.StartQuest(player, questId);
                    htmlPageId = 1003;//quest_accept_1
                    break;
                case 1003://HACTION_QUEST_REFUSE_1
                    htmlPageId = 1004;//quest_refuse_1
                    break;
                case 1004://HACTION_QUEST_REFUSE_2
                    htmlPageId = 1005;//quest_refuse_2
                    break;
                case 1005://HACTION_QUEST_REFUSE_3
                    htmlPageId = 1006;//quest_refuse_3
                    break;
                case 1006://HACTION_QUEST_REFUSE_4
                    htmlPageId = 1007;//quest_refuse_4
                    break;
                case 1007://HACTION_ASK_QUEST_ACCEPT
                    htmlPageId = 4;//ask_quest_accept
                    break;
                case 20000://HACTION_QUEST_ACCEPT_SIMPLE
                    QuestService.StartQuest(player, questId);
                    htmlPageId = 0;//HTML_PAGE_NULL
                    break;
                case 20001://HACTION_QUEST_REFUSE_SIMPLE
                    htmlPageId = 0;//HTML_PAGE_NULL
                    break;
                case 20002://HACTION_CHECK_USER_HAS_QUEST_ITEM_SIMPLE
                    htmlPageId = 0;//HTML_PAGE_NULL
                    break;
                default:
                    if (link.Id >= 1011 && link.Id <= 5106)
                    {
                        htmlPageId = (short)link.Id;
                    }
                    break;
                    #endregion
            }
            player.SendPacket(new SP_ShowDialogWindow(creature, htmlPageId, questId));
        }
    }
}
