using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_BlockList : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SP_BlockList());
        }
    }
}
