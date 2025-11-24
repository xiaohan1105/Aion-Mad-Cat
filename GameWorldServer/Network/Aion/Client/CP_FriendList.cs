using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_FriendList : ClientPacket
    {
        public override void RunProcessPacket()
        {
            Connection.AionConnection().Player.PlayerController.OnFriendList();
        }
    }
}
