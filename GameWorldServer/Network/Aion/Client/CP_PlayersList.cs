using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_PlayersList : ClientPacket
    {
        int m_playOk2;

        public override void ReadProcessPacket()
        {
            m_playOk2 = ReadInt();
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SP_AccountInfo());
            Connection.SendPacket(new SP_AccountInfo());
            Connection.SendPacket(new SP_PlayerCreateType());
            Connection.SendPacket(new SP_PlayersList(true));
            Connection.SendPacket(new SP_PlayersList(false));
        }
    }
}
