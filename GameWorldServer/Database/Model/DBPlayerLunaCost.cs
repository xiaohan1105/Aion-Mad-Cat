using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("players_luna_costs")]
    public class DBPlayerLunaCost : DbData
    {
        protected uint m_playerId;
        protected int m_costId;
        protected byte m_turns;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("cost_id")]
        public int CostId { get => m_costId; set { m_costId = value; OnPropertyChanged(); } }
        [DbColumn("turns")]
        [DbDefaultValue(0)]
        public byte Turns { get => m_turns; set { m_turns = value; OnPropertyChanged(); } }

        public DBPlayerLunaCost() : base()
        {

        }
        public DBPlayerLunaCost(uint playerId, int costId) : base()
        {
            m_playerId = playerId;
            m_costId = costId;
        }
    }
}
