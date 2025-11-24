using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate
{
    public class AttackMultiplyCalculateObserver : AttackCalculateObserver
    {
        #region Variables
        protected Func<float> m_attackerPhyMultiply;
        protected Func<float> m_attackerMagMultiply;
        #endregion
        #region Properties
        public override float PhysicalDamageMultiplier => m_attackerPhyMultiply?.Invoke() ?? base.PhysicalDamageMultiplier;
        public override float MagicalDamageMultiplier => m_attackerMagMultiply?.Invoke() ?? base.MagicalDamageMultiplier;
        #endregion
        public static AttackMultiplyCalculateObserver CreateDamageMultiplyObserver(Func<float> damageMultiplierFunc) => new AttackMultiplyCalculateObserver(damageMultiplierFunc);
        public static AttackMultiplyCalculateObserver CreatePhysicalDamageMultiplyObserver(Func<float> damageMultiplierFunc) => new AttackMultiplyCalculateObserver(damageMultiplierFunc, true);
        public static AttackMultiplyCalculateObserver CreateMagicalDamageMultiplyObserver(Func<float> damageMultiplierFunc) => new AttackMultiplyCalculateObserver(damageMultiplierFunc, false);
        protected AttackMultiplyCalculateObserver(Func<float> damageMultiplierFunc, bool phy) : base()
        {
            if (phy) m_attackerPhyMultiply = damageMultiplierFunc;
            else m_attackerMagMultiply = damageMultiplierFunc;
        }
        protected AttackMultiplyCalculateObserver(Func<float> damageMultiplierFunc) : base()
        {
            m_attackerPhyMultiply = damageMultiplierFunc;
            m_attackerMagMultiply = damageMultiplierFunc;
        }
    }
}
