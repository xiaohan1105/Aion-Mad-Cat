using System;

namespace GameWorldServer.Model.Skills
{
    public class PlayerChainSkill
    {
        #region Variables
        protected string m_categoryName;
        protected byte m_count;
        protected DateTime m_useTime;
        #endregion
        #region Properties
        public string CategoryName => m_categoryName;
        public byte Count { get => m_count; set => m_count = value; }
        public DateTime UseTime { get => m_useTime; set => m_useTime = value; }
        #endregion
        public PlayerChainSkill() : this(string.Empty, 0, DateTime.MinValue)
        {

        }

        public PlayerChainSkill(string categoryName, byte count, DateTime useTime)
        {
            m_categoryName = categoryName;
            m_count = count;
            m_useTime = useTime;
        }

        public void UpdateChainSkill(string category)
        {
            m_categoryName = category;
            m_count = 0;
            m_useTime = DateTime.Now;
        }
    }
}
