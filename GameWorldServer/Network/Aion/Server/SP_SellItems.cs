using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.Trade.Templates;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SellItems : ServerPacket
    {
        NpcObject m_npcObject;
        List<NpcGoodsList> m_goodsLists;
        int m_sellRate;

        public SP_SellItems(NpcObject npcObject, int sellRate, List<NpcGoodsList> goodsLists)
        {
            m_npcObject = npcObject;
            m_sellRate = sellRate;
            m_goodsLists = goodsLists;
        }

        public override void WritePacket()
        {
            WriteUInt(m_npcObject.ObjectId);
            WriteByte((byte)m_npcObject.NpcTemplate.NpcTradeType);
            WriteInt(m_sellRate);
            WriteShort(257);
            WriteShort(m_goodsLists.Count);
            foreach (var goods in m_goodsLists)
            {
                WriteInt(goods.Id);
            }
        }
    }
}
