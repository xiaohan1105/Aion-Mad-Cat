using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AfterTime : ServerPacket
    {
        public override void WritePacket()
        {
            WriteShort(1);
            WriteInt(0);
        }
    }
}
