using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Enums;
using MathCore;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("pets")]
    public class DBPet : DbData
    {
        #region Variables
        protected uint m_objectId;
        protected uint m_playerId;
        protected int m_templateId;
        protected string m_name;
        protected DateTime m_birthday;
        protected int m_decoration;
        protected int m_color;
        protected DateTime? m_expireTime;
        protected PetHungryLevel m_hungryLevel;
        protected int m_feedProgress;
        protected string m_dopingBag = "0,0,0,0,0,0,0,0";
        protected DateTime m_reuseTime;
        protected DateTime m_moodStarted;
        protected int m_shuggleCounter;
        protected long m_moodCdStarted;
        protected long m_giftCdStarted;
        #endregion
        #region Column properties
        [DbPrimaryKey]
        [DbIdLock(GameIdStorageType.Players)]
        [DbColumn("object_id")]
        public uint ObjectId { get => m_objectId; set { m_objectId = value; } }
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("template_id")]
        public int TemplateId { get => m_templateId; set { m_templateId = value; OnPropertyChanged(); } }
        [DbColumn("name")]
        public string Name { get => m_name; set { m_name = value; OnPropertyChanged(); } }
        [DbColumn("birthday")]
        public DateTime Birthday { get => m_birthday; set { m_birthday = value; OnPropertyChanged(); } }
        [DbColumn("decoration")]
        public int Decoration { get => m_decoration; set { m_decoration = value; OnPropertyChanged(); } }
        [DbColumn("color")]
        public int Color { get => m_color; set { m_color = value; OnPropertyChanged(); } }
        [DbColumn("expire_time")]
        public DateTime? ExpireTime { get => m_expireTime; set { m_expireTime = value; OnPropertyChanged(); } }
        [DbColumn("hungry_level")]
        public PetHungryLevel HungryLevel { get => m_hungryLevel; set { m_hungryLevel = value; OnPropertyChanged(); } }
        [DbColumn("feed_progress")]
        public int FeedProgress { get => m_feedProgress; set { m_feedProgress = value; OnPropertyChanged(); } }
        [DbColumn("doping_bag")]
        [DbDefaultValue("0,0,0,0,0,0,0,0")]
        public string DopingBag { get => m_dopingBag; set { m_dopingBag = value; OnPropertyChanged(); } }
        [DbColumn("reuse_time")]
        public DateTime ReuseTime { get => m_reuseTime; set { m_reuseTime = value; OnPropertyChanged(); } }
        [DbColumn("mood_started")]
        public DateTime MoodStarted { get => m_moodStarted; set { m_moodStarted = value; OnPropertyChanged(); } }
        [DbColumn("shuggle_counter")]
        public int ShuggleCounter { get => m_shuggleCounter; set { m_shuggleCounter = value; OnPropertyChanged(); } }
        [DbColumn("mood_cd_started")]
        public long MoodCdStarted { get => m_moodCdStarted; set { m_moodCdStarted = value; OnPropertyChanged(); } }
        [DbColumn("gift_cd_started")]
        public long GiftCdStarted { get => m_giftCdStarted; set { m_giftCdStarted = value; OnPropertyChanged(); } }
        #endregion
        public DBPet() : base()
        {

        }

        public DBPet(uint objectId, uint playerId, int templateId, string name, int decoration, int color, DateTime? expireTime) : base()
        {
            m_objectId = objectId;
            m_playerId = playerId;
            m_templateId = templateId;
            m_name = name;
            m_decoration = decoration;
            m_color = color;
            m_expireTime = expireTime;
            m_hungryLevel = PetHungryLevel.Hungry;
            m_birthday = DateTime.Now;
        }
    }
}
