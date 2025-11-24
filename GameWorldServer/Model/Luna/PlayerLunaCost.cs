using GameWorldServer.Database.Model;

namespace GameWorldServer.Model.Luna
{
    public class PlayerLunaCost
    {
        #region Variables
        protected DBPlayerLunaCost m_dBPlayerLunaCost;
        #endregion
        #region Properties
        public DBPlayerLunaCost DBPlayerLunaCost => m_dBPlayerLunaCost;
        public int CostId => m_dBPlayerLunaCost.CostId;
        public byte Turns { get => m_dBPlayerLunaCost.Turns; set => m_dBPlayerLunaCost.Turns = value; }
        #endregion
        public PlayerLunaCost(DBPlayerLunaCost dBPlayerLunaCost)
        {
            m_dBPlayerLunaCost = dBPlayerLunaCost;
        }

        public PlayerLunaCost(uint playerId, int costId)
        {
            m_dBPlayerLunaCost = new DBPlayerLunaCost(playerId, costId);
        }
    }
}
