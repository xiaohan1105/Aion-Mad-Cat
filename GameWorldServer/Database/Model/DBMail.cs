using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Factories;
using GameWorldServer.Model.Mail.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("mails")]
    public class DBMail : DbData
    {
        #region Variables
        protected uint m_objectId;
        protected uint m_recipientId;
        protected string m_senderName;
        protected string m_title;
        protected string m_message;
        protected MailType m_type;
        protected DateTime m_recievedTime;
        protected bool m_readed;
        protected uint? m_itemObjectId;
        protected long m_kinah;
        protected long m_abyssPoint;
        #endregion
        #region Column properties
        [DbPrimaryKey]
        [DbIdLock(GameIdStorageType.Mails)]
        [DbColumn("object_id")]
        public uint ObjectId { get => m_objectId; set { m_objectId = value; OnPropertyChanged(); } }
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("recipient_id")]
        public uint RecipientId { get => m_recipientId; set { m_recipientId = value; OnPropertyChanged(); } }
        [DbColumn("sender_name")]
        public string SenderName { get => m_senderName; set { m_senderName = value; OnPropertyChanged(); } }
        [DbColumn("title")]
        public string Title { get => m_title; set { m_title = value; OnPropertyChanged(); } }
        [DbColumn("message")]
        public string Message { get => m_message; set { m_message = value; OnPropertyChanged(); } }
        [DbColumn("type")]
        public MailType Type { get => m_type; set { m_type = value; OnPropertyChanged(); } }
        [DbColumn("recieved_time")]
        public DateTime RecievedTime { get => m_recievedTime; set { m_recievedTime = value; OnPropertyChanged(); } }
        [DbColumn("readed")]
        public bool Readed { get => m_readed; set { m_readed = value; OnPropertyChanged(); } }
        [DbForeignKey(typeof(DBItem), "object_id", ForeignKeyType.OnUpdateCascade, ForeignKeyType.OnDeleteSetNull)]
        [DbColumn("item_object_id")]
        [DbDefaultValue(null)]
        public uint? ItemObjectId { get => m_itemObjectId; set { m_itemObjectId = value; OnPropertyChanged(); } }
        [DbColumn("kinah")]
        public long Kinah { get => m_kinah; set { m_kinah = value; OnPropertyChanged(); } }
        [DbColumn("abyss_point")]
        public long AbyssPoint { get => m_abyssPoint; set { m_abyssPoint = value; OnPropertyChanged(); } }
        #endregion
        public DBMail() : base()
        {

        }

        public DBMail(uint objectId, uint recipientId, string senderName, string title, string message, MailType type, uint? itemObjectId, long kinah, long abyssPoint) : base()
        {
            m_objectId = objectId;
            m_recipientId = recipientId;
            m_senderName = senderName;
            m_title = title;
            m_message = message;
            m_type = type;
            m_recievedTime = DateTime.Now;
            m_readed = false;
            m_itemObjectId = itemObjectId;
            m_kinah = kinah;
            m_abyssPoint = abyssPoint;
        }
    }
}
