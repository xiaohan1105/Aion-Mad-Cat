using Common.Network.Packets.Aion;
using GameWorldServer.Model.Broker.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerRegisterItem : ClientPacket
    {
        #region Variables
        uint m_itemObjId;
        long m_price;
        long m_count;
        bool m_partSale;
        #endregion
        public override void ReadProcessPacket()
        {
            ReadUInt();//broker id
            m_itemObjId = ReadUInt();
            m_price = ReadLong();
            m_count = ReadLong();
            m_partSale = ReadBool();
        }

        public override void RunProcessPacket()
        {
            BrokerService.Instance.RegisterItem(Connection.AionConnection().Player, m_itemObjId, m_price, m_count, m_partSale);
        }
    }
}
