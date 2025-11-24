using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("client_settings")]
    public class DBClientSetting : DbData
    {
        protected uint m_playerId;
        protected byte[] m_uiSetting;
        protected byte[] m_shortcuts;
        protected byte[] m_houseBuddies;
        protected DeniedStatus m_deny = 0;
        protected short m_display = 0;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("ui_setting")]
        [DbDefaultValue(null)]
        public byte[] UiSetting { get => m_uiSetting; set { m_uiSetting = value; OnPropertyChanged(); } }
        [DbColumn("shortcuts")]
        [DbDefaultValue(null)]
        public byte[] Shortcuts { get => m_shortcuts; set { m_shortcuts = value; OnPropertyChanged(); } }
        [DbColumn("house_buddies")]
        [DbDefaultValue(null)]
        public byte[] HouseBuddies { get => m_houseBuddies; set { m_houseBuddies = value; OnPropertyChanged(); } }
        [DbColumn("deny")]
        [DbDefaultValue(0)]
        public DeniedStatus Deny { get => m_deny; set { m_deny = value; OnPropertyChanged(); } }
        [DbColumn("display")]
        [DbDefaultValue(0)]
        public short Display { get => m_display; set { m_display = value; OnPropertyChanged(); } }
        public DBClientSetting() : base()
        {

        }
        public DBClientSetting(uint playerId) : base()
        {
            m_playerId = playerId;
        }
    }
}
