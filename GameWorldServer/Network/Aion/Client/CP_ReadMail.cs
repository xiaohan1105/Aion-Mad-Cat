using Common.Network.Packets.Aion;
using GameWorldServer.Model.Mail.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ReadMail : ClientPacket
    {
        uint m_letterId;
        public override void ReadProcessPacket()
        {
            m_letterId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            MailService.ReadMail(Connection.AionConnection().Player, m_letterId);
        }
    }
}
