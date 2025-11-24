using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Broker.Enums;
using GameWorldServer.Model.Broker.Services;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerSearch : ClientPacket
    {
        #region Variables
        BrokerSortType m_sortType;
        short m_page;
        BrokerItemMask m_mask;
        List<int> m_items;
        #endregion
        public override void ReadProcessPacket()
        {
            ReadUInt();//Broker id
            m_sortType = (BrokerSortType)ReadByte();
            m_page = ReadShort();
            m_mask = (BrokerItemMask)ReadShort();
            short count = ReadShort();
            m_items = new List<int>();
            for (int i = 0; i < count; i++)
            {
                m_items.Add(ReadInt());
            }
        }
        public override void RunProcessPacket()
        {
            Log.Hack($"Mask {m_mask.ToString()} value: {(int)m_mask}");
            BrokerService.Instance.ShowRequstedItems(Connection.AionConnection().Player, m_mask, m_page, m_sortType, m_items);
        }
    }
}
