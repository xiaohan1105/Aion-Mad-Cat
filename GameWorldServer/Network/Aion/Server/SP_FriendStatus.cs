using Common.Network.Packets.Aion;
using GameWorldServer.Model.Friends.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_FriendStatus : ServerPacket
    {
        FriendStatus m_status;

        public SP_FriendStatus(FriendStatus status)
        {
            m_status = status;
        }

        public override void WritePacket()
        {
            WriteByte((byte)m_status);
        }
    }
}
