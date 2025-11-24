using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("players_lunas")]
    public class DBPlayerLuna : DbData
    {
        protected uint m_playerId;
        protected int m_consume;
        protected int m_keys;
        protected byte m_wardrobeSlots;
        protected string m_wardrobes = "0,0,0,0,0,0,0,0";

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("consume")]
        [DbDefaultValue(0)]
        public int Consume { get => m_consume; set { m_consume = value; OnPropertyChanged(); } }
        [DbColumn("keys")]
        [DbDefaultValue(0)]
        public int Keys { get => m_keys; set { m_keys = value; OnPropertyChanged(); } }
        [DbColumn("wardrobe_slots")]
        [DbDefaultValue(0)]
        public byte WardrobeSlots { get => m_wardrobeSlots; set { m_wardrobeSlots = value; OnPropertyChanged(); } }
        [DbColumn("wardrobes")]
        public string Wardrobes { get => m_wardrobes; set { m_wardrobes = value; OnPropertyChanged(); } }

        public DBPlayerLuna() : base()
        {

        }
        public DBPlayerLuna(uint playerId) : base()
        {
            m_playerId = playerId;
        }
    }
}
