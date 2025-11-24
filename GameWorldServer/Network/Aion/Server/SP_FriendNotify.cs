using Common.Network.Packets.Aion;
using GameWorldServer.Model.Friends.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_FriendNotify : ServerPacket
    {
        string m_name;
        FriendNotify m_notify;

        public SP_FriendNotify(string name, FriendNotify notify)
        {
            m_name = name;
            m_notify = notify;
        }

        public override void WritePacket()
        {
            WriteString(m_name);
            WriteByte((byte)m_notify);
        }
    }
}
