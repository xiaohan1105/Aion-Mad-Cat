using Common.Network.Packets.Aion;
using GameWorldServer.Model.Broker.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerUnregisterItem : ClientPacket
    {
        #region Variables
        uint m_itemObjId;
        #endregion
        public override void ReadProcessPacket()
        {
            ReadUInt();//broker id
            m_itemObjId = ReadUInt();
        }
        public override void RunProcessPacket()
        {
            BrokerService.Instance.UnregisterItem(Connection.AionConnection().Player, m_itemObjId);
        }
    }
}
