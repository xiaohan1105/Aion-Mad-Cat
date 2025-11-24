using Common.Network.Packets.Aion;
using GameWorldServer.Model.Friends.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_FriendRequest : ClientPacket
    {
        string m_name;

        public override void ReadProcessPacket()
        {
            m_name = ReadString();
        }

        public override void RunProcessPacket()
        {
            FriendService.FriendRequest(Connection.AionConnection().Player, m_name);
        }
    }
}
