using Common.Network.Packets.Aion;
using Common.Utilities;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_FriendList : ServerPacket
    {
        public override void WritePacket()
        {
            var friends = Connection.AionConnection().Player.Friends;
            WriteShort(-friends.Friends.Count);
            WriteByte(0);
            foreach (var friend in friends.Friends)
            {
                WriteUInt(friend.FriendId);
                WriteString(friend.Name);
                WriteInt(friend.Level);
                WriteInt((int)friend.Class);
                WriteBool(friend.Online);
                WriteInt(friend.WorldId);
                WriteInt(friend.LastOnline.ToUnixSec());
                WriteString(friend.Note);
                WriteByte((byte)friend.Status);

                WriteInt(0);
                WriteByte(0);//House

                WriteString(friend.FriendNote);
            }
        }
    }
}
