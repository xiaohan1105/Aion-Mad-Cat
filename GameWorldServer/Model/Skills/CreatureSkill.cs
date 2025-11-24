namespace GameWorldServer.Model.Skills
{
    public class CreatureSkill : ICreatureSkill
    {
        #region Variables
        protected ushort m_id;
        protected ushort m_level;
        #endregion
        #region Properties
        public ushort Id => m_id;
        public ushort Level => m_level;
        #endregion
        public CreatureSkill(ushort id, ushort level)
        {
            m_id = id;
            m_level = level;
        }
    }
}
