using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Trade;
using GameWorldServer.Model.Trade.Enums;
using GameWorldServer.Model.Trade.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SellOrBuyItems : ClientPacket
    {
        uint m_sellerObjectId;
        short m_itemsCount;
        TradeAction m_action;
        TradeList m_tradeList;

        public override void ReadProcessPacket()
        {
            m_sellerObjectId = ReadUInt();
            m_action = (TradeAction)ReadShort();
            m_itemsCount = ReadShort();
            m_tradeList = new TradeList();

            for (short i = 0; i < m_itemsCount; i++)
            {
                m_tradeList.AddTradeItem(ReadInt(), ReadLong());
            }
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            if (!player.NearbyList.Contains(m_sellerObjectId)) return;
            var seller = player.NearbyList[m_sellerObjectId];
            NpcObject sellerNpc = null;
            if(seller is NpcObject)
            {
                sellerNpc = (NpcObject)seller;
            }
            switch (m_action)
            {
                case TradeAction.PrivateStore:
                    if (seller is PlayerObject)
                    {
                        //TODO
                    }
                    break;
                case TradeAction.Repurchase:
                    TradeService.RepurchaseFromShop(player, m_tradeList);
                    break;
                case TradeAction.BuyFromShop:
                    TradeService.PerformBuyFromShop(player, sellerNpc, m_tradeList);
                    break;
                case TradeAction.BuyFromAbyssShop:
                    break;
                case TradeAction.BuyFromToken1Shop:
                case TradeAction.BuyFromToken2Shop:
                    TradeService.PerformBuyFromTokenShop(player, sellerNpc, m_tradeList);
                    break;
                case TradeAction.SellToShop:
                    TradeService.PerformSellToShop(player, m_tradeList);
                    break;
                case TradeAction.SellFromMiol:
                    break;
                case TradeAction.SellFromPet:
                    break;
                case TradeAction.SellFromInventory:
                    break;
                default:
                    break;
            }
        }
    }
}
