using Common.Network.Packets.Aion;
using GameWorldServer.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Message : ServerPacket
    {
        ChatType m_type;
        ACreatureObject m_sender;
        string m_message;

        public SP_Message(ACreatureObject sender, ChatType type, string message)
        {
            m_sender = sender;
            m_type = type;
            m_message = message;
        }

        public override void WritePacket()
        {
            WriteByte((byte)m_type);
            WriteByte(0);//read all
            WriteUInt(m_sender?.ObjectId ?? 0);
            switch (m_type)
            {
                case ChatType.Normal:
                case ChatType.Yellow:
                case ChatType.Command:
                    WriteShort(0);
                    WriteString(m_message);
                    break;
                default:
                    break;
            }
        }
    }
}
