using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Attack
{
    public class PlayerAttackController : ACreatureAttackController
    {
        #region Properties
        public PlayerObject PlayerOwner => (PlayerObject)m_owner;
        #endregion

        public PlayerAttackController() : base()
        {
        }
        #region Events
        public override void OnAttacked(ACreatureObject attacker, ushort skillId, SkillType type, StatAction action, int damage, EffectType log, bool notifyDamage = true)
        {
            if (m_owner.CreatureStats.AlreadyDespawn) return;

            m_owner.CreatureController.CancelCast();

            base.OnAttacked(attacker, skillId, type, action, damage, log, notifyDamage);

            m_owner.SendPacketNearbyObjects(new SP_AttackStatus(m_owner, attacker, damage, action, skillId, log), true);
        }
        #endregion
        #region Actions
        public override void AttackTarget(ACreatureObject target, short time, byte type)
        {
            if (!GameMathHelper.IsInAttackRange(m_owner, target)) return;

            base.AttackTarget(target, time, type);
        }
        public void AttackTarget(ACreatureObject target, byte attackNo, short time, byte type)
        {
            if (!GameMathHelper.IsInAttackRange(m_owner, target)) return;

            m_attackNumber = attackNo;

            base.AttackTarget(target, time, type);
        }
        #endregion
    }
}
