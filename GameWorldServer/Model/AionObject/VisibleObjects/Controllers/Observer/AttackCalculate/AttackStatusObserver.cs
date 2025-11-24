using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate
{
    public class AttackStatusObserver : AttackCalculateObserver
    {
        #region Variables
        protected Func<AttackStatus, bool> m_attackerStatusFunc;
        #endregion
        public static AttackStatusObserver CreateAttackerObserver(Func<AttackStatus, bool> attackerStatusFunc) => new AttackStatusObserver(attackerStatusFunc);
        public static AttackStatusObserver CreateAttackerHitObserver(Func<AttackStatus, bool> attackerHitStatusFunc) => new AttackStatusObserver(attackerHitStatusFunc);
        public static AttackStatusObserver CreateAttackObserver(Func<AttackStatus, bool> attackerStatusFunc) => new AttackStatusObserver(attackerStatusFunc);
        protected AttackStatusObserver(Func<AttackStatus, bool> attackStatusFunc) : base()
        {
            m_attackerStatusFunc = attackStatusFunc;
        }
        public override bool CheckAttackerStatus(AttackStatus attackStatus)
        {
            return m_attackerStatusFunc?.Invoke(attackStatus) ?? base.CheckAttackerStatus(attackStatus);
        }
        public override bool CheckAttackerHitStatus(AttackStatus attackStatus)
        {
            return m_attackerStatusFunc?.Invoke(attackStatus) ?? base.CheckAttackerHitStatus(attackStatus);
        }
        public override bool CheckAttackStatus(AttackStatus attackStatus)
        {
            return m_attackerStatusFunc?.Invoke(attackStatus) ?? base.CheckAttackStatus(attackStatus);
        }
    }
}
