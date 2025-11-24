using AiCore.Enums;
using AiCore.Templates.Enums;
using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers.Attack
{
    public class NpcAttackController : ACreatureAttackController
    {
        #region Variables
        protected SimpleTask[] m_battleTimers;
        protected long m_lastAttackTime;
        protected long m_nextAttackTime;
        #endregion
        #region Properties
        public NpcObject NpcOwner => (NpcObject)m_owner;
        public int NextAttackInterval
        {
            get
            {
                var lastAttackDelay = Utility.CurrentUnixMillisec - m_lastAttackTime;
                int attackDelay = m_owner.CreatureStats.AttackDelay.Value;

                int nextAttack = 0;
                
                if (lastAttackDelay < attackDelay)
                    nextAttack = (int)(attackDelay - lastAttackDelay);
                
                return nextAttack;
            } 
        }
        public bool IsNextAttackScheduled => m_nextAttackTime <= Utility.CurrentUnixMillisec;
        public long NextAttackTime { get => m_nextAttackTime; set => m_nextAttackTime = value; }
        #endregion
        public NpcAttackController() : base()
        {
            m_battleTimers = new SimpleTask[Enum.GetValues<BTimerIndicator>().Length];
        }
        #region Events
        #endregion
        #region Actions
        #endregion
        public override void OnAttacked(ACreatureObject attacker, ushort skillId, SkillType type, StatAction action, int damage, EffectType log, bool notifyDamage = true)
        {
            if (m_owner.CreatureStats.AlreadyDespawn) return;

            base.OnAttacked(attacker, skillId, type, action, damage, log, notifyDamage);
            m_owner.SendPacketNearbyObjects(new SP_AttackStatus(m_owner, attacker, damage, action, skillId, log));
        }
        public void UpdateLastAttackTime()
        {
            m_lastAttackTime = Utility.CurrentUnixMillisec;
        }
        public void UpdateNextAttackTime()
        {
            m_nextAttackTime = Utility.CurrentUnixMillisec + m_owner.CreatureStats.AttackDelay.Value;
        }
        public void AddBattleTimer(BTimerIndicator indicator, int delay)
        {
            var index = (int)indicator;
            if (index >= m_battleTimers.Length)
                return;
            m_battleTimers[index]?.Deactivate();
            m_battleTimers[index] = ThreadPoolManager.Schedule($"BattleTimer_{indicator}_{delay}_{m_owner.ObjectId}", () =>
            {
                m_owner.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.BattleTimer, AiEnv.OnBattleTimerEvent(m_owner, indicator));
            }, delay);
        }
        public override void StartAttack(ACreatureObject target)
        {
            UpdateNextAttackTime();
            base.StartAttack(target);
            NpcAutoAttackTaskManager.Instance.Add(NpcOwner);
            UpdateLastAttackTime();
        }
        public override void StopAttack()
        {
            NpcAutoAttackTaskManager.Instance.Remove(NpcOwner);
            base.StopAttack();
            m_nextAttackTime = 0;
        }
    }
}
