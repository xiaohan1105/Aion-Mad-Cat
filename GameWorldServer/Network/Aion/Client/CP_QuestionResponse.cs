using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_QuestionResponse : ClientPacket
    {
        #region Variables
        int m_messageId;
        bool m_response;
        uint m_senderId;
        #endregion
        public override void ReadProcessPacket()
        {
            m_messageId = ReadInt();
            m_response = ReadBool();

            ReadByte();
            ReadShort();

            m_senderId = ReadUInt();

            ReadInt();
            ReadShort();
        }

        public override void RunProcessPacket()
        {
            Connection.AionConnection().Player.PlayerController.Respond(m_messageId, m_response);
        }
    }
}
