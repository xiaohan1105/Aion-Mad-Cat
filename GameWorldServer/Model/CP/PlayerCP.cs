using GameWorldServer.Database.Model;
using GameWorldServer.Model.CP.Templates;

namespace GameWorldServer.Model.CP
{
    public class PlayerCP : UseCp
    {
        #region Variables
        protected DBPlayerCp m_dBPlayerCp;
        #endregion
        #region Properties
        public DBPlayerCp DBPlayerCp => m_dBPlayerCp;
        public override short Point => m_dBPlayerCp.Point;
        #endregion
        public PlayerCP(DBPlayerCp dBPlayerCp) : base(dBPlayerCp.Id, dBPlayerCp.Point)
        {
            m_dBPlayerCp = dBPlayerCp;
        }
        public PlayerCP(uint playerId, int templateId, short point = 0) : base(templateId, point)
        {
            m_dBPlayerCp = new DBPlayerCp(playerId, templateId, point);
        }
        public void AddPoint(short point)
        {
            m_dBPlayerCp.Point += point;
        }
    }
}
