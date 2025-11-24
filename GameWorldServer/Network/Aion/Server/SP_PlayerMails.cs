using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Mail;
using GameWorldServer.Model.Mail.Containers;
using GameWorldServer.Model.Mail.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerMails : ServerPacket
    {
        #region Variables
        byte m_action;
        MailSystemMessage m_message;
        PlayerMails m_mails;
        PlayerMail m_letter;
        bool m_expressOnly;
        uint m_letterId;
        MailAttachmentType m_attachmentType;
        #endregion
        #region Creates
        public static SP_PlayerMails CreateMailState() => new SP_PlayerMails() { m_action = 0 };
        public static SP_PlayerMails CreateMailSystemMessage(MailSystemMessage message) => new SP_PlayerMails() { m_action = 1, m_message = message };
        public static SP_PlayerMails CreateMailBoxInfo(bool expressOnly = false) => new SP_PlayerMails() { m_action = 2, m_expressOnly = expressOnly };
        public static SP_PlayerMails CreateReadMail(PlayerMail letter) => new SP_PlayerMails() { m_action = 3, m_letter = letter };
        public static SP_PlayerMails CreateGetMailAttachments(uint letterId, MailAttachmentType attachmentType) => new SP_PlayerMails() { m_action = 5, m_letterId = letterId, m_attachmentType = attachmentType };
        public static SP_PlayerMails CreateRemovedMails() => new SP_PlayerMails() { m_action = 6 };
        #endregion
        public override void WritePacket()
        {
            m_mails = Connection.AionConnection().Player.Mails;
            WriteByte(m_action);
            switch (m_action)
            {
                case 0:
                    //WriteShort(m_mails.LetterCount);
                    //WriteShort(m_mails.UnreadCount);
                    //WriteShort(m_mails.ExpressCount);
                    //WriteShort(m_mails.BlackcloudCount);
                    WriteShort(1);
                    WriteShort(0);
                    WriteShort(0);
                    WriteShort(0);
                    break;
                case 1:
                    WriteByte((byte)m_message);
                    break;
                case 2:
                    WriteUInt(m_mails.PlayerId);
                    WriteBool(false);
                    WriteShort(1);
                    var mails = m_expressOnly ? m_mails.ExpressLetters : m_mails.Letters;
                    foreach (var mail in mails)
                    {
                        WriteUInt(mail.ObjectId);
                        WriteString(mail.SenderName);
                        WriteString(mail.Title);
                        WriteBool(mail.Readed);
                        WriteInt(mail.RecievedTime.ToUnixSec());
                        WriteUInt(mail.ItemObjectId);
                        WriteLong(mail.Kinah);
                        WriteLong(mail.AbyssPoint);
                        WriteByte((byte)mail.Type);
                    }
                    break;
                case 3:
                    WriteUInt(m_mails.PlayerId);
                    WriteInt(1);
                    WriteInt(0);
                    WriteUInt(m_letter.ObjectId);
                    WriteUInt(m_letter.RecipientId);
                    WriteString(m_letter.SenderName);
                    WriteString(m_letter.Title);
                    WriteString(m_letter.Message);

                    WriteUInt(m_letter.ItemObjectId);
                    if (m_letter.ItemObjectId != 0)
                    {
                        WriteInt(m_letter.Item.TemplateId);
                        WriteLong(m_letter.Item.Count);
                        WriteAionDescription(m_letter.Item.Template.Description.AionId);
                        ItemPacket.CreateItemPacket(m_mails.Owner, m_letter.Item).WriteBlob(this);
                    }
                    else Skip(16);

                    WriteLong(m_letter.Kinah);
                    WriteLong(m_letter.AbyssPoint);
                    WriteByte(0);
                    WriteInt(m_letter.RecievedTime.ToUnixSec());
                    WriteByte((byte)m_letter.Type);
                    break;
                case 5:
                    WriteUInt(m_letterId);
                    WriteByte((byte)m_attachmentType);
                    WriteBool(true);
                    break;
                case 6:
                    WriteInt(m_mails.LetterCount + m_mails.UnreadCount * 0x10000);
                    WriteInt(m_mails.ExpressCount + m_mails.BlackcloudCount);
                    WriteShort(m_mails.RemovedMails.Count);
                    foreach (var mail in m_mails.RemovedMails)
                    {
                        WriteUInt(mail.ObjectId);
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
