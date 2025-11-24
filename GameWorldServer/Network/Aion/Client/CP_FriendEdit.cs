using Common.Network.Packets.Aion;
using GameWorldServer.Model.Friends.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_FriendEdit : ClientPacket
    {
        string m_name, m_note;
        public override void ReadProcessPacket()
        {
            m_name = ReadString();
            m_note = ReadString();
        }
        public override void RunProcessPacket()
        {
            FriendService.FriendNote(Connection.AionConnection().Player, m_name, m_note);
        }
    }
}
