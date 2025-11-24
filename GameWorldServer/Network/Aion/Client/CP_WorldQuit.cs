using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_WorldQuit : ClientPacket
    {
        bool m_logout;
        public override void ReadProcessPacket()
        {
            m_logout = ReadByte() == 1;
        }

        public override void RunProcessPacket()
        {
            Connection.AionConnection().Player?.PlayerController.OnLogout(!m_logout);
        }
    }
}
