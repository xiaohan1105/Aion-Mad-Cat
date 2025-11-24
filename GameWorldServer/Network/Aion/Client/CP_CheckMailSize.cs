using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_CheckMailSize : ClientPacket
    {
        byte m_type;
        public override void ReadProcessPacket()
        {
            m_type = ReadByte();
        }

        public override void RunProcessPacket()
        {
            //TODO Mail size
        }
    }
}
