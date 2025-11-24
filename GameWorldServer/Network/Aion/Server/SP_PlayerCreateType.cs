using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerCreateType : ServerPacket
    {
        public override void WritePacket()
        {
            WriteByte(4);//2 Normal, 4 Avatar
        }
    }
}
