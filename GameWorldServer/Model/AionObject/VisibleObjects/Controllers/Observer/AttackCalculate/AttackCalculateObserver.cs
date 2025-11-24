using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate
{
    public class AttackCalculateObserver
    {
        #region Variables
        private int m_calculateId;
        #endregion
        #region Properties
        public int CalculateId => m_calculateId;
        public virtual float PhysicalDamageMultiplier => 1f;
        public virtual float MagicalDamageMultiplier => 1f;
        #endregion
        protected AttackCalculateObserver()
        {
            m_calculateId = GameIdFactory.Instance.NextId(GameIdStorageType.Observers);
        }
        public virtual void CheckShield(IEnumerable<AttackResult> attackList, ACreatureObject attacker)
        {

        }

        public virtual bool CheckAttackerStatus(AttackStatus attackStatus)
        {
            return false;
        }

        public virtual bool CheckAttackerHitStatus(AttackStatus attackStatus)
        {
            return false;
        }

        public virtual bool CheckAttackStatus(AttackStatus attackStatus)
        {
            return false;
        }
    }
}
