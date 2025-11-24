using AiCore.Enums;
using Common.Utilities;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack
{
    public abstract class ACreatureAttackController
    {
        #region Variables
        protected ACreatureObject m_owner;
        protected ACreatureObject m_lastAttacker;
        protected ACreatureObject m_killer;

        protected ACreatureObject m_mostHated;

        protected ConcurrentDictionary<uint, AggroInfo> m_aggroList;

        protected byte m_attackNumber;
        #endregion
        #region Properties
        public IEnumerable<ACreatureObject> AggroCreatures => m_aggroList.Values.Select(a => a.Attacker);
        public IEnumerable<PlayerObject> AggroPlayers => m_aggroList.Values.Where(a => a.Attacker is PlayerObject).Select(a => a.Attacker as PlayerObject);
        public ACreatureObject RandomAggroCreature => m_aggroList.Values.ElementAt(Utility.Random.Next(m_aggroList.Count)).Attacker;
        public ACreatureObject LastAttacker => m_lastAttacker;
        public ACreatureObject Killer => m_killer;
        public ACreatureObject MostHated => m_aggroList.ElementAtOrDefault(0).Value?.Attacker ?? null;
        public ACreatureObject SecondHated => m_aggroList.ElementAtOrDefault(1).Value?.Attacker ?? MostHated;
        public ACreatureObject ThirdHated => m_aggroList.ElementAtOrDefault(2).Value?.Attacker ?? SecondHated;
        public ACreatureObject MostDamaged => m_aggroList.MaxBy(a => a.Value.Damage).Value?.Attacker ?? null;
        public ACreatureObject MostHp => m_aggroList.MaxBy(a => a.Value.Attacker.CreatureStats.HealthPoint).Value?.Attacker ?? null;
        #endregion
        public ACreatureAttackController()
        {
            m_aggroList = new ConcurrentDictionary<uint, AggroInfo>();
            m_mostHated = null;
        }

        internal void SetOwner([NotNull] ACreatureObject creature)
        {
            if (m_owner == null)
            {
                m_owner = creature;
                m_owner.ObserverController.AddObserver(ActionObserver.CreateDeathAction((killer) => m_killer = killer));
            }
        }
        #region Events
        public virtual void OnAttacked(ACreatureObject attacker, ushort skillId, SkillType type, StatAction action, int damage, EffectType log, bool notifyDamage = true)
        {
            if (damage == 0)
            {
                notifyDamage = false;
            }
            if (notifyDamage)
            {
                AiNotifyService.OnAttacked(m_owner.CreatureController.CreatureAi, attacker);

                attacker.ObserverController.NotifyAttackObservers(m_owner);
                m_owner.ObserverController.NotifyAttackedObservers(attacker);

                if (skillId != 0)
                {
                    attacker.ObserverController.NotifySkillAttackObservers(m_owner);
                    m_owner.ObserverController.NotifySkillAttackedObservers(attacker);
                    m_owner.ObserverController.NotifySpelledObservers(attacker);
                }
                else
                {
                    attacker.ObserverController.NotifyNormalAttackObservers(m_owner);
                    m_owner.ObserverController.NotifyNormalAttackedObservers(attacker);
                }

                switch (type)
                {
                    case SkillType.Physical:
                        attacker.ObserverController.NotifyPhysicalAttackObservers(m_owner);
                        m_owner.ObserverController.NotifyPhysicalAttackObservers(attacker);
                        break;
                    case SkillType.Magical:
                        attacker.ObserverController.NotifyMagicalAttackObservers(m_owner);
                        m_owner.ObserverController.NotifyMagicalAttackedObservers(attacker);
                        break;
                    default:
                        break;
                }
            }

            if (m_owner is PlayerObject player && player.IsAdmin)//TODO Inmortal
            {
                //return;
            }

            if (damage > m_owner.CreatureStats.HealthPoint)
                damage = m_owner.CreatureStats.HealthPoint + 1;

            AddDamage(attacker, damage);

            m_owner.CreatureStats.ReduceHealthPoint(damage, attacker);
        }
        /// <summary>
        /// A tulajdonost támadás érte
        /// </summary>
        /// <param name="attacker"></param>
        /// <param name="skillId"></param>
        /// <param name="damage"></param>
        /// <param name="statAction"></param>
        /// <param name="effectAction"></param>
        /// <param name="notifyDamage"></param>
        public void OnAttacked(ACreatureObject attacker, ushort skillId, int damage, SkillType type = SkillType.Physical, StatAction statAction = StatAction.Regular, EffectType effectAction = EffectType.Utility, bool notifyDamage = true)
        {
            OnAttacked(attacker, skillId, type, statAction, damage, effectAction, notifyDamage);
        }

        public void OnAttacked(ACreatureObject attacker, int damage, SkillType type = SkillType.Physical, bool notifyDamage = true)
        {
            OnAttacked(attacker, 0, type, StatAction.Regular, damage, EffectType.Utility, notifyDamage);
        }

        #endregion
        #region Actions
        public virtual void AttackTarget(ACreatureObject target, short time = 0, byte type = 0)
        {
            bool addAttackObservers = true;

            AttackType attackType = m_owner.AttackType;
            List<AttackResult> attackResult;
            if (attackType.HasFlag(AttackType.Physical))
            {
                attackResult = AttackUtils.CalculatePhysicalAttackResult(m_owner, target);
            }
            else
            {
                attackResult = AttackUtils.CalculateMagicalAttackResult(m_owner, target, attackType.GetElement());
            }

            int damage = 0;
            foreach (var result in attackResult)
            {
                if (result.AttackStatus == AttackStatus.Resist || result.AttackStatus == AttackStatus.Dodge)
                {
                    addAttackObservers = false;
                }
                damage += result.Damage;
            }

            m_owner.SendPacketNearbyObjects(new SP_Attack(m_owner, target, m_attackNumber, time, attackType, attackResult.ToArray()), true);

            m_attackNumber++;

            if (addAttackObservers)
                m_owner.ObserverController.NotifyAttackObservers(target);

            if (time == 0) target.AttackController.OnAttacked(m_owner, damage);
            else ThreadPoolManager.Schedule($"{m_owner.ObjectId}_AttackTarget", () => target.AttackController.OnAttacked(m_owner, damage), time);
        }
        public void AddHatePoint(ACreatureObject target, int hatePoint)
        {
            var ai = GetAggroInfo(target);
            ai.AddHate(hatePoint);

            UpdateMostHated();
        }
        public int GetHating(ACreatureObject target)
        {
            return GetAggroInfo(target)?.Hate ?? 0;
        }
        public void StopHating(ACreatureObject target, bool notify = true)
        {
            var ai = GetAggroInfo(target);
            ai.AddHate(-ai.Hate);

            if (notify)
                UpdateMostHated();
        }
        public virtual void StopAttack()
        {
            AiEmoteService.StopAttackEmote(m_owner);
        }
        public virtual void StartAttack(ACreatureObject target)
        {
            m_owner.Controller.ChangeTarget(target);
            AddHatePoint(target, 1);
            AiEmoteService.StartAttackEmote(m_owner, target);
        }
        protected void AddDamage(ACreatureObject attacker, int damage)
        {
            var ai = GetAggroInfo(attacker);

            ai.AddDamage(damage);
            ai.AddHate(damage);

            m_lastAttacker = attacker;

            m_owner.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Damaged, AiEnv.OnDamage(m_owner, attacker));
            m_owner.ObserverController.NotifyDamagedObservers(attacker);

            UpdateMostHated();
        }
        public void RemoveAggro(ACreatureObject aCreatureObject)
        {
            m_aggroList.TryRemove(aCreatureObject.ObjectId, out _);

            UpdateMostHated();
        }
        protected AggroInfo GetAggroInfo(ACreatureObject attacker)
        {
            if (!m_aggroList.ContainsKey(attacker.ObjectId))
            {
                m_aggroList.TryAdd(attacker.ObjectId, new AggroInfo(attacker));
            }
            return m_aggroList[attacker.ObjectId];
        }
        public void ClearAggroList()
        {
            m_aggroList.Clear();
            m_mostHated = null;
            m_attackNumber = 0;
        }
        public void UpdateMostHated()
        {
            ACreatureObject mostHated = null, attacker;
            int maxHate = 0;
            foreach (var aggroInfo in m_aggroList)
            {
                if (aggroInfo.Value == null) continue;

                if (aggroInfo.Value.Attacker is ACreatureObject)
                {
                    attacker = aggroInfo.Value.Attacker;
                    if (attacker.CreatureStats.AlreadyDespawn)
                    {
                        aggroInfo.Value.AddHate(-aggroInfo.Value.Hate);
                    }
                    if (aggroInfo.Value.Hate > maxHate)
                    {
                        mostHated = attacker;
                        maxHate = aggroInfo.Value.Hate;
                    }
                }
            }
            m_aggroList.OrderBy(a => a.Value.Hate);
            if (m_mostHated != mostHated)
            {
                m_mostHated = mostHated;
                m_owner.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.MostHatingUpdated, AiEnv.Default(m_owner));
            }
        }
        #endregion
    }
}
