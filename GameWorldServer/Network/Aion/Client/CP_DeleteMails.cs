using Common.Network.Packets.Aion;
using GameWorldServer.Model.Mail.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_DeleteMails : ClientPacket
    {
        uint[] m_letterIds;
        public override void ReadProcessPacket()
        {
            var count = ReadByte();
            m_letterIds = new uint[count];
            for (int i = 0; i < count; i++)
            {
                ReadByte();//unk
                m_letterIds[i] = ReadUInt();
            }
        }

        public override void RunProcessPacket()
        {
            MailService.DeleteMails(Connection.AionConnection().Player, m_letterIds);
        }
    }
}
