using Common.Network.Packets.Aion;
using GameWorldServer.Model.Mail.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ReadExpressMail : ClientPacket
    {
        bool m_open;
        public override void ReadProcessPacket()
        {
            m_open = ReadBool();
        }

        public override void RunProcessPacket()
        {
            MailService.ReadExpressMails(Connection.AionConnection().Player, m_open);
        }
    }
}
