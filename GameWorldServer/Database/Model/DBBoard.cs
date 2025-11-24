using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("boards")]
    public class DBBoard : DbData
    {
        #region Variables
        protected uint m_playerId;
        protected int m_tableId;
        protected int m_position;
        protected long m_boradMask;
        protected int m_freeDices;
        protected int m_dices;
        protected int m_resetCount;
        #endregion
        #region Column properties
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("table_id")]
        public int TableId { get => m_tableId; set { m_tableId = value; OnPropertyChanged(); } }
        [DbColumn("position")]
        public int Position { get => m_position; set { m_position = value; OnPropertyChanged(); } }
        [DbColumn("board_mask")]
        public long BoradMask { get => m_boradMask; set { m_boradMask = value; OnPropertyChanged(); } }
        [DbColumn("free_dices")]
        public int FreeDices { get => m_freeDices; set { m_freeDices = value; OnPropertyChanged(); } }
        [DbColumn("dices")]
        public int Dices { get => m_dices; set { m_dices = value; OnPropertyChanged(); } }
        [DbColumn("reset_count")]
        public int ResetCount { get => m_resetCount; set { m_resetCount = value; OnPropertyChanged(); } }
        #endregion
        public DBBoard() : base()
        {

        }

        public DBBoard(uint playerId, int tableId, int position, long boradMask, int dices, int freeDices, int resetCount)
        {
            m_playerId = playerId;
            m_tableId = tableId;
            m_position = position;
            m_boradMask = boradMask;
            m_dices = dices;
            m_freeDices = freeDices;
            m_resetCount = resetCount;
        }
    }
}
