using Common.Network.Packets.Aion;
using GameWorldServer.Model.Friends.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_FriendStatus : ClientPacket
    {
        FriendStatus m_status;
        public override void ReadProcessPacket()
        {
            m_status = (FriendStatus)ReadByte();
        }

        public override void RunProcessPacket()
        {
            Connection.AionConnection().Player.Friends.ChangeStatus(m_status);
        }
    }
}
