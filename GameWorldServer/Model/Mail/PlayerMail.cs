using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.Mail.Enums;
using System;

namespace GameWorldServer.Model.Mail
{
    public class PlayerMail
    {
        #region Variables
        protected DBMail m_dBMail;
        protected ItemObject m_item;
        #endregion
        #region Properties
        public DBMail DBMail => m_dBMail;
        public uint ObjectId => m_dBMail.ObjectId;
        public uint RecipientId => m_dBMail.RecipientId;
        public string SenderName => m_dBMail.SenderName;
        public string Title => m_dBMail.Title;
        public string Message => m_dBMail.Message;
        public MailType Type => m_dBMail.Type;
        public DateTime RecievedTime => m_dBMail.RecievedTime;
        public bool Readed { get => m_dBMail.Readed; set { m_dBMail.Readed = value; } }
        public uint ItemObjectId => m_dBMail.ItemObjectId.HasValue ? m_dBMail.ItemObjectId.Value : 0;
        public ItemObject Item { get => m_item; set { m_item = value; m_dBMail.ItemObjectId = value == null ? null : value.ObjectId; } }
        public long Kinah { get => m_dBMail.Kinah; set => m_dBMail.Kinah = value; }
        public long AbyssPoint { get => m_dBMail.AbyssPoint; set => m_dBMail.AbyssPoint = value; }
        #endregion
        public PlayerMail(DBMail dBMail) { m_dBMail = dBMail; }
        public PlayerMail(uint objectId, uint recipientId, string senderName, string title, string message, MailType type, ItemObject item, long kinah, long abyssPoint) : this(new DBMail(objectId, recipientId, senderName, title, message, type, item?.ObjectId ?? null, kinah, abyssPoint)) 
        {
            m_item = item;
        }
    }
}
