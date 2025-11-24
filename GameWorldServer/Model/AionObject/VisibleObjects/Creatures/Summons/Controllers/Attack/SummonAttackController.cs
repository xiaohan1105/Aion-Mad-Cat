using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers.Attack
{
    public class SummonAttackController : ACreatureAttackController
    {
        #region Properties
        public SummonObject SummonOwner => (SummonObject)m_owner;
        #endregion
        #region Actions
        public void AttackTarget(ACreatureObject target, byte attackNo, short time, byte type)
        {
            m_attackNumber = attackNo;

            base.AttackTarget(target, time, type);
        }
        #endregion
        #region Events
        public override void OnAttacked(ACreatureObject attacker, ushort skillId, SkillType type, StatAction action, int damage, EffectType log, bool notifyDamage = true)
        {
            if (m_owner.CreatureStats.AlreadyDespawn || SummonOwner.Mode == SummonMode.Release) return;

            m_owner.CreatureController.CancelCast();

            base.OnAttacked(attacker, skillId, type, action, damage, log, notifyDamage);

            m_owner.SendPacketNearbyObjects(new SP_AttackStatus(m_owner, attacker, damage, action, skillId, log), true);
            SummonOwner.Master.PlayerController.OnUpdateSummon();
        }
        #endregion
    }
}
