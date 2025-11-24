using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Unk127 : ServerPacket
    {
        public override void WritePacket()
        {
            WriteShort(0);
            WriteBool(false);
        }
    }
}
