using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model
{
    public class AggroInfo
    {
        #region Variables
        protected ACreatureObject m_attacker;
        protected int m_damage;
        protected int m_hate;
        #endregion
        #region Properties
        public ACreatureObject Attacker => m_attacker;
        public int Damage => m_damage;
        public int Hate => m_hate;
        #endregion
        public AggroInfo(ACreatureObject attacker)
        {
            m_attacker = attacker;
        }

        public void AddDamage(int damage)
        {
            m_damage += damage;
            if (m_damage < 0) m_damage = 0;
        }
        public void AddHate(int hate)
        {
            m_hate += hate;
            if (m_hate < 1) m_hate = 1;
        }
    }
}
