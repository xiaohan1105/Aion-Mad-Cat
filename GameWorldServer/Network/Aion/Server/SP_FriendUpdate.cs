using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Friends;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_FriendUpdate : ServerPacket
    {
        PlayerFriend m_friend;

        public SP_FriendUpdate(PlayerFriend friend)
        {
            m_friend = friend;
        }

        public override void WritePacket()
        {
            WriteString(m_friend.Name);
            WriteInt(m_friend.Level);
            WriteInt((int)m_friend.Class);
            WriteBool(m_friend.Online);
            WriteInt(m_friend.WorldId);
            WriteInt(m_friend.LastOnline.ToUnixSec());
            WriteString(m_friend.Note);
            WriteByte((byte)m_friend.Status);
        }
    }
}
