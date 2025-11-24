using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("recipes")]
    public class DBPlayerRecipe : DbData
    {
        protected uint m_playerId;
        int m_id;
        ushort m_usedCount;
        long m_cooltime;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("recipe_id")]
        public int Id { get => m_id; set { m_id = value; OnPropertyChanged(); } }
        [DbColumn("used_count")]
        [DbDefaultValue(0)]
        public ushort UsedCount { get => m_usedCount; set { m_usedCount = value; OnPropertyChanged(); } }
        [DbColumn("cooltime")]
        [DbDefaultValue(0)]
        public long Cooltime { get => m_cooltime; set { m_cooltime = value; OnPropertyChanged(); } }
        public DBPlayerRecipe() : base()
        {

        }

        public DBPlayerRecipe(uint playerId, int id) : base()
        {
            m_playerId = playerId;
            m_id = id;
            m_usedCount = 0;
            m_cooltime = 0;
        }
    }
}
