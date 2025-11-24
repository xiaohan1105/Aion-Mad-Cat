using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Pong : ServerPacket
    {
        public override void WritePacket()
        {
            WriteShort(0);
        }
    }
}
