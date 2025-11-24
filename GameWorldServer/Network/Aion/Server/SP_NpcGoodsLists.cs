using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Trade.Enums;
using GameWorldServer.Model.Trade.Templates;
using System.Collections.Generic;
using static GameWorldServer.Model.Trade.Templates.NpcGoodsList;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_NpcGoodsLists : ServerPacket
    {
        PlayerObject m_player;
        NpcObject m_npc;
        List<NpcGoodsList> m_goodsLists;
        int m_buyRate, m_sellRate;

        public SP_NpcGoodsLists(NpcObject npc, List<NpcGoodsList> goodsLists, int buyRate, int sellRate)
        {
            m_npc = npc;
            m_goodsLists = goodsLists;
            m_buyRate = buyRate;
            m_sellRate = sellRate;
        }

        public override void WritePacket()
        {
            m_player = ((AionClientConnection)Connection).Player;
            WriteUInt(m_npc.ObjectId);
            WriteByte((byte)m_npc.NpcTemplate.NpcTradeType);
            WriteInt(m_buyRate);
            WriteInt(m_sellRate);
            WriteBool(true);
            WriteBool(true);
            WriteShort(m_goodsLists.Count);
            List<GoodsItem> limitItems = new List<GoodsItem>();
            foreach (var goods in m_goodsLists)
            {
                WriteInt(goods.Id);
                limitItems.AddRange(goods.LimitedItems);
            }
            WriteShort(limitItems.Count);
            foreach (var item in limitItems)
            {
                WriteInt(item.ItemId);
                WriteShort(item.BuyLimit);//Minus player count
                WriteShort(item.SellLimit);//Minus player count
            }
        }
    }
}
