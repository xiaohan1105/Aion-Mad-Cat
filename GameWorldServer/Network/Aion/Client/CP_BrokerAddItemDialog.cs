using Common.Network.Packets.Aion;
using GameWorldServer.Model.Broker.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerAddItemDialog : ClientPacket
    {
        #region Variables
        uint m_itemObjId;
        #endregion
        public override void ReadProcessPacket()
        {
            m_itemObjId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            BrokerService.Instance.ShowAddItemDialog(Connection.AionConnection().Player, m_itemObjId);
        }
    }
}
