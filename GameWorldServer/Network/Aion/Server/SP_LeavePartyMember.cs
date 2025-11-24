using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_LeavePartyMember : ServerPacket
    {
        public override void WritePacket()
        {
            WriteInt(0);
            WriteByte(0);
            WriteInt(0x3F);
            WriteInt(0);
            WriteShort(0);
        }
    }
}
