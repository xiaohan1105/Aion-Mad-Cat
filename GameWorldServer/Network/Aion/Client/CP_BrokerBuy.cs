using Common.Network.Packets.Aion;
using GameWorldServer.Model.Broker.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerBuy : ClientPacket
    {
        #region Variables
        uint m_itemObjId;
        long m_count;
        #endregion
        public override void ReadProcessPacket()
        {
            ReadUInt();//broker id
            m_itemObjId = ReadUInt();
            m_count = ReadLong();
        }

        public override void RunProcessPacket()
        {
            BrokerService.Instance.BuyItem(Connection.AionConnection().Player, m_itemObjId, m_count);
        }
    }
}
