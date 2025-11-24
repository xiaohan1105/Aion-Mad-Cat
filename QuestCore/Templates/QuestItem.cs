namespace QuestCore.Templates
{
    public class QuestItem
    {
        #region Variables
        protected string m_itemName;
        protected long m_count;
        #endregion
        #region Properties
        public string Name => m_itemName;
        public long Count => m_count;
        #endregion
        public QuestItem(string itemName, long count = 1)
        {
            m_itemName = itemName;
            m_count = count;
        }
    }
}
