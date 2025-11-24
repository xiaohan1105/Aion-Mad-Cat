using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Mail.Enums;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Mail.Containers
{
    public class PlayerMails
    {
        #region Variables
        protected PlayerObject m_owner;
        protected ConcurrentDictionary<uint, PlayerMail> m_mails;
        protected ConcurrentBag<PlayerMail> m_removedMail;
        #endregion
        #region Properties
        public readonly uint PlayerId;
        public PlayerObject Owner => m_owner;
        public IEnumerable<PlayerMail> Letters => m_mails.Values.OrderBy(l => l.RecievedTime);
        public IEnumerable<PlayerMail> UnreadLetters => m_mails.Values.Where(l => !l.Readed).OrderBy(m => m.RecievedTime);
        public IEnumerable<PlayerMail> ExpressLetters => m_mails.Values.Where(l => l.Type == MailType.Express).OrderBy(m => m.RecievedTime);
        public IEnumerable<PlayerMail> BlackcloudLetters => m_mails.Values.Where(l => l.Type == MailType.Normal).OrderBy(m => m.RecievedTime);
        public ConcurrentBag<PlayerMail> RemovedMails => m_removedMail;
        public int LetterCount => m_mails.Count;
        public int UnreadCount => m_mails.Count(l => !l.Value.Readed);
        public int ExpressCount => m_mails.Count(l => l.Value.Type == MailType.Express);
        public int BlackcloudCount => m_mails.Count(l => l.Value.Type == MailType.Blackcloud);
        public PlayerMail this[uint letterId] => m_mails.ContainsKey(letterId) ? m_mails[letterId] : null;
        #endregion
        public PlayerMails(uint playerId, IEnumerable<PlayerMail> mails = null)
        {
            PlayerId = playerId;
            if (mails != null && mails.Count() > 0)
                m_mails = new ConcurrentDictionary<uint, PlayerMail>(mails.ToDictionary(m => m.ObjectId));
            else
                m_mails = new ConcurrentDictionary<uint, PlayerMail>();
            m_removedMail = new ConcurrentBag<PlayerMail>();
        }
        public void SetPlayer(PlayerObject player)
        {
            if (m_owner == null) m_owner = player;
            InitItems();
        }
        public PlayerMail GetLetter(uint letterId) => m_mails.ContainsKey(letterId) ? m_mails[letterId] : null;
        public void AddMail(PlayerMail letter)
        {
            m_mails.TryAdd(letter.ObjectId, letter);
            m_owner.PlayerController.OnNewMail();
            // if recipient have opened mail list we should update it
            //if (recipientMailbox.mailBoxState != 0)
            //{
            //    boolean isPostman = (recipientMailbox.mailBoxState & MailboxState.EXPRESS) == MailboxState.EXPRESS;
            //    PacketSendUtility.sendPacket(recipient, new SM_MAIL_SERVICE(recipient, recipientMailbox.getLetters(), isPostman));
            //}
            if (letter.Type == MailType.Express)
            {
                m_owner.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_POSTMAN_NOTIFY);
            }
        }
        public void RemoveMail(uint letterId)
        {
            PlayerMail removed;
            if (m_mails.TryRemove(letterId, out removed))
            {
                m_removedMail.Add(removed);
            }
        }
        protected void InitItems()
        {
            var storage = m_owner.GetStorage(StorageType.Mailbox);
            foreach (var mail in m_mails)
            {
                if (mail.Value.ItemObjectId != 0)
                {
                    mail.Value.Item = storage.GetItem(mail.Value.ItemObjectId);
                }
            }
        }
    }
}
