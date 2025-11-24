using Common.Network.Packets.Aion;
using GameWorldServer.Model.Mail.Enums;
using GameWorldServer.Model.Mail.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SendMail : ClientPacket
    {
        string m_recipientName, m_title, m_message;
        uint m_itemObjectId;
        long m_itemCount, m_kinah;
        MailType m_type;
        public override void ReadProcessPacket()
        {
            m_recipientName = ReadString();
            m_title = ReadString();
            m_message = ReadString();
            m_itemObjectId = ReadUInt();
            m_itemCount = ReadLong();
            m_kinah = ReadLong();
            m_type = (MailType)ReadByte();
        }

        public override void RunProcessPacket()
        {
            MailService.SendMail(Connection.AionConnection().Player, m_recipientName, m_title, m_message, m_type, m_kinah, m_itemObjectId, m_itemCount);
        }
    }
}
