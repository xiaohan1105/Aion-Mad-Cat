using Common.Network.Packets.Aion;
using GameWorldServer.Model.Friends.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_FriendDelete : ClientPacket
    {
        string m_name;
        public override void ReadProcessPacket()
        {
            m_name = ReadString();
        }

        public override void RunProcessPacket()
        {
            FriendService.DeleteFriend(Connection.AionConnection().Player, m_name);
        }
    }
}
