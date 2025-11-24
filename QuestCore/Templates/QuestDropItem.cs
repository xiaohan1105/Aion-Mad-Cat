using QuestCore.Enums;

namespace QuestCore.Templates
{
    public class QuestDropItem : QuestItem
    {
        #region Variables
        protected string[] m_monsters;
        protected byte m_prob;
        protected QuestDropType m_eachMember;
        #endregion
        #region Properties
        public string[] Monsters => m_monsters;
        public byte Prob => m_prob;
        public QuestDropType EeachMember => m_eachMember;
        #endregion

        public QuestDropItem(string[] monsters, string itemName, byte prob, QuestDropType eachMember) : base(itemName)
        {
            m_monsters = monsters;
            m_prob = prob;
            m_eachMember = eachMember;
        }
    }
}
