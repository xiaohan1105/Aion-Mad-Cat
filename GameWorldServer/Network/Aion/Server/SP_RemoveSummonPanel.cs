using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_RemoveSummonPanel : ServerPacket
    {
        public override void WritePacket()
        {
            WriteShort(0);// unk
            WriteByte(0);// possible mod
        }
    }
}
