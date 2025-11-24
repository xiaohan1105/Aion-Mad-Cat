using Common.Network.Packets.Aion;
using GameWorldServer.Model.Mail.Enums;
using GameWorldServer.Model.Mail.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_GetMailAttachment : ClientPacket
    {
        #region Variables
        protected uint m_letterId;
        protected MailAttachmentType m_type;

        public override void ReadProcessPacket()
        {
            m_letterId = ReadUInt();
            m_type = (MailAttachmentType)ReadByte();
        }

        public override void RunProcessPacket()
        {
            var player = Connection.AionConnection().Player;
            MailService.GetMailAttachment(player, m_letterId, m_type);
        }
        #endregion

    }
}
