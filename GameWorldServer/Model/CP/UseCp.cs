using GameWorldServer.Data;
using GameWorldServer.Model.CP.Templates;

namespace GameWorldServer.Model.CP
{
    public class UseCp
    {
        #region Variables
        protected UseCpTemplate m_template;
        protected short m_point;
        #endregion
        #region Properties
        public UseCpTemplate Template => m_template;
        public virtual short Point => m_point;
        #endregion
        public UseCp(int templateId, short point)
        {
            m_template = DataManager.Instance.UseCpTemplates[templateId];
            m_point = point;
        }
    }
}
