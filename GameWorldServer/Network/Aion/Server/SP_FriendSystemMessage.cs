using Common.Network.Packets.Aion;
using GameWorldServer.Model.Friends.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_FriendSystemMessage : ServerPacket
    {
        string m_name;
        FriendSystemMessage m_message;

        public SP_FriendSystemMessage(string name, FriendSystemMessage message)
        {
            m_name = name;
            m_message = message;
        }

        public override void WritePacket()
        {
            WriteString(m_name);
            WriteByte((byte)m_message);
        }
    }
}
