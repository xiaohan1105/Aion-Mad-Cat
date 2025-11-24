using Common.Network.Packets.Aion;
using GameWorldServer.Model.Broker.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerSelledItems : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            ReadUInt();
        }

        public override void RunProcessPacket()
        {
            BrokerService.Instance.ShowSelledItems(Connection.AionConnection().Player);
        }
    }
}
