using Common.Network.Packets.Aion;
using GameWorldServer.Model.Broker.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BrokerCollectMoney : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            ReadUInt();
        }

        public override void RunProcessPacket()
        {
            BrokerService.Instance.CollectMoney(Connection.AionConnection().Player);
        }
    }
}
