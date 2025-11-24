using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.Borad.Templates;

namespace GameWorldServer.Model.Borad
{
    public class PlayerBoard
    {
        #region Variables
        protected DBBoard m_dBBoard;
        protected BoardTemplate m_table;
        #endregion
        #region Properties
        public DBBoard DBBoard => m_dBBoard;
        public BoardTemplate Table => m_table;
        public int TableId { get => m_dBBoard.TableId; set { m_dBBoard.TableId = value; m_table = DataManager.Instance.BoardTemplates[value]; } }
        public int Position { get => m_dBBoard.Position; set { m_dBBoard.Position = value; } }
        public long BoradMask { get => m_dBBoard.BoradMask; set { m_dBBoard.BoradMask = value; } }
        public int FreeDices { get => m_dBBoard.FreeDices; set { m_dBBoard.FreeDices = value; } }
        public int Dices { get => m_dBBoard.Dices; set { m_dBBoard.Dices = value; } }
        public int ResetCount { get => m_dBBoard.ResetCount; set { m_dBBoard.ResetCount = value; } }
        #endregion
        public PlayerBoard(DBBoard dBBoard)
        {
            m_dBBoard = dBBoard;
            m_table = DataManager.Instance.BoardTemplates[TableId];
        }
        public PlayerBoard(uint playerId, int tableId, int position, long boradMask, int dices, int freeDices, int resetCount) : this(new DBBoard(playerId, tableId, position, boradMask, dices, freeDices, resetCount))
        {

        }
    }
}
