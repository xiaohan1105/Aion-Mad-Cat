using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Broker.Enums;
using GameWorldServer.Model.Broker.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerInfo : ClientPacket
    {
        #region Variables
        BrokerSortType m_sortType;
        short m_page;
        BrokerItemMask m_mask;
        #endregion
        public override void ReadProcessPacket()
        {
            ReadUInt();//Broker id
            m_sortType = (BrokerSortType)ReadByte();
            m_page = ReadShort();
            m_mask = (BrokerItemMask)ReadShort();
        }
        public override void RunProcessPacket()
        {
            Log.Hack($"Mask {m_mask} value: {(int)m_mask}");
            BrokerService.Instance.ShowRequstedItems(Connection.AionConnection().Player, m_mask, m_page, m_sortType);
        }
    }
}
