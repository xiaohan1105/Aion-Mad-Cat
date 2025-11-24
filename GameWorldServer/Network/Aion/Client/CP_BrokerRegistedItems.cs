using Common.Network.Packets.Aion;
using GameWorldServer.Model.Broker.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerRegistedItems : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            ReadUInt();
        }

        public override void RunProcessPacket()
        {
            BrokerService.Instance.ShowRegistedItems(Connection.AionConnection().Player);
        }
    }
}
