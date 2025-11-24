using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Enums;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer
{
    public class ObserverController
    {
        protected ConcurrentDictionary<ObserverType, ConcurrentDictionary<int, ActionObserver>> m_observers;
        protected ConcurrentDictionary<int, AttackCalculateObserver> m_attackCalculateObservers;

        public ObserverController()
        {
            m_observers = new ConcurrentDictionary<ObserverType, ConcurrentDictionary<int, ActionObserver>>();
            m_attackCalculateObservers = new ConcurrentDictionary<int, AttackCalculateObserver>();
        }

        public void AddObserver(ActionObserver action)
        {
            if (action == null) return;

            if (!m_observers.ContainsKey(action.Type))
                m_observers.TryAdd(action.Type, new ConcurrentDictionary<int, ActionObserver>());

            m_observers[action.Type].TryAdd(action.CalculateId, action);
        }
        public void AddAttackCalculateObserver(AttackCalculateObserver attackCalculate)
        {
            if (attackCalculate == null) return;

            m_attackCalculateObservers.TryAdd(attackCalculate.CalculateId, attackCalculate);
        }
        public void RemoveObserver(ActionObserver action)
        {
            if (action == null) return;

            if (m_observers.ContainsKey(action.Type))
                m_observers[action.Type].TryRemove(action.CalculateId, out _);

            GameIdFactory.Instance.FreeId(GameIdStorageType.Observers, action.CalculateId);
        }
        public void RemoveAttackCalculateObserver(AttackCalculateObserver attackCalculate)
        {
            if (attackCalculate == null) return;

            m_attackCalculateObservers.TryRemove(attackCalculate.CalculateId, out _);

            GameIdFactory.Instance.FreeId(GameIdStorageType.Observers, attackCalculate.CalculateId);
        }
        #region Notifications
        public void NotifyMoveObservers()
        {
            NotifyObservers(ObserverType.Move);
        }
        public void NotifyReviveObservers()
        {
            NotifyObservers(ObserverType.Revive);
        }
        public void NotifyDespawnObservers()
        {
            NotifyObservers(ObserverType.Despawn);
        }
        public void NotifyDeathObservers(ACreatureObject lastAttacker)
        {
            NotifyObservers(ObserverType.Death, lastAttacker);
        }
        public void NotifyAttackObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.Attack, creature);
        }
        public void NotifyAttackedObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.Attacked, creature);
        }
        public void NotifySpelledObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.Spelled, creature);
        }
        public void NotifyDamagedObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.Damaged, creature);
        }
        public void NotifyNormalAttackObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.NormalAttack, creature);
        }
        public void NotifyPhysicalAttackObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.PhysicalAttack, creature);
        }
        public void NotifyMagicalAttackObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.MagicalAttack, creature);
        }
        public void NotifySkillAttackObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.SkillAttack, creature);
        }
        public void NotifyNormalAttackedObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.NormalAttacked, creature);
        }
        public void NotifyPhysicalAttackedObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.PhysicalAttacked, creature);
        }
        public void NotifyMagicalAttackedObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.MagicalAttacked, creature);
        }
        public void NotifySkillAttackedObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.SkillAttacked, creature);
        }
        public void NotifyDotAttackedObservers(ACreatureObject creature)
        {
            NotifyObservers(ObserverType.DotAttacked, creature);
        }
        public void NotifyHealObservers(ACreatureObject healed)
        {
            NotifyObservers(ObserverType.Heal, healed);
        }
        public void NotifyHealedObservers(ACreatureObject healer)
        {
            NotifyObservers(ObserverType.Healed, healer);
        }
        public void NotifyEquipObservers(PlayerObject player, ItemObject itemObject)
        {
            NotifyObservers(ObserverType.Equip, player, itemObject);
        }
        public void NotifyUnEquipObservers(PlayerObject player, ItemObject itemObject)
        {
            NotifyObservers(ObserverType.UnEquip, player, itemObject);
        }
        public void NotifySkillUseObservers(SkillObject skill)
        {
            NotifyObservers(ObserverType.SkillUse, skill);
        }
        public void NotifySkillEndObservers(SkillObject skill)
        {
            NotifyObservers(ObserverType.SkillEnd, skill);
        }
        public void NotifyStartEffectObservers(SkillEffect skillEffect)
        {
            NotifyObservers(ObserverType.StartEffect, skillEffect);
        }
        public void NotifyEndEffectObservers(SkillEffect skillEffect)
        {
            NotifyObservers(ObserverType.EndEffect, skillEffect);
        }
        public void NotifyAbnormalStatusSettedObservers(AbnormalState status)
        {
            NotifyObservers(ObserverType.AbnormalStateSetted, status);
        }
        public void NotifySummonReleaseObservers()
        {
            NotifyObservers(ObserverType.SummonRelease);
        }
        public void NotifyJoinedTeamObservers()
        {
            NotifyObservers(ObserverType.JoinedTeam);
        }
        public void NotifyLeavedTeamObservers()
        {
            NotifyObservers(ObserverType.LeavedTeam);
        }
       
        void NotifyObservers(ObserverType type, params object[] objects)
        {
            if (!m_observers.ContainsKey(type)) return;
            ConcurrentDictionary<int, ActionObserver> observers = m_observers[type];
            switch (type)
            {
                case ObserverType.Move:
                    foreach (var observer in observers)
                    {
                        observer.Value.MoveAction?.Invoke();
                    }
                    break;
                case ObserverType.Attack:
                    foreach (var observer in observers)
                    {
                        observer.Value.AttackAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.Attacked:
                    foreach (var observer in observers)
                    {
                        observer.Value.AttackedAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.Spelled:
                    foreach (var observer in observers)
                    {
                        observer.Value.SpelledAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.Damaged:
                    foreach (var observer in observers)
                    {
                        observer.Value.DamagedAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.NormalAttack:
                    foreach (var observer in observers)
                    {
                        observer.Value.NormalAttackAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.PhysicalAttack:
                    foreach (var observer in observers)
                    {
                        observer.Value.PhysicalAttackAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.MagicalAttack:
                    foreach (var observer in observers)
                    {
                        observer.Value.MagicalAttackAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.SkillAttack:
                    foreach (var observer in observers)
                    {
                        observer.Value.SkillAttackAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.NormalAttacked:
                    foreach (var observer in observers)
                    {
                        observer.Value.NormalAttackedAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.PhysicalAttacked:
                    foreach (var observer in observers)
                    {
                        observer.Value.PhysicalAttackedAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.MagicalAttacked:
                    foreach (var observer in observers)
                    {
                        observer.Value.MagicalAttackedAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.SkillAttacked:
                    foreach (var observer in observers)
                    {
                        observer.Value.SkillAttackedAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.Heal:
                    foreach (var observer in observers)
                    {
                        observer.Value.HealAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.Healed:
                    foreach (var observer in observers)
                    {
                        observer.Value.HealedAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.Equip:
                    foreach (var observer in observers)
                    {
                        observer.Value.EquipAction?.Invoke((PlayerObject)objects[0], (ItemObject)objects[1]);
                    }
                    break;
                case ObserverType.UnEquip:
                    foreach (var observer in observers)
                    {
                        observer.Value.UnEquipAction?.Invoke((PlayerObject)objects[0], (ItemObject)objects[1]);
                    }
                    break;
                case ObserverType.SkillUse:
                    foreach (var observer in observers)
                    {
                        observer.Value.SkillUseAction?.Invoke((SkillObject)objects[0]);
                    }
                    break;
                case ObserverType.StartEffect:
                    foreach (var observer in observers)
                    {
                        observer.Value.StartEffectAction?.Invoke((SkillEffect)objects[0]);
                    }
                    break;
                case ObserverType.EndEffect:
                    foreach (var observer in observers)
                    {
                        observer.Value.EndEffectAction?.Invoke((SkillEffect)objects[0]);
                    }
                    break;
                case ObserverType.Death:
                    foreach (var observer in observers)
                    {
                        observer.Value.DeathAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.Revive:
                    foreach (var observer in observers)
                    {
                        observer.Value.ReviveAction?.Invoke();
                    }
                    break;
                case ObserverType.Despawn:
                    foreach (var observer in observers)
                    {
                        observer.Value.DespawnAction?.Invoke();
                    }
                    break;
                case ObserverType.DotAttacked:
                    foreach (var observer in observers)
                    {
                        observer.Value.DotAttackedAction?.Invoke((ACreatureObject)objects[0]);
                    }
                    break;
                case ObserverType.ItemUse:
                    foreach (var observer in observers)
                    {
                        observer.Value.ItemUseAction?.Invoke((ItemObject)objects[0]);
                    }
                    break;
                case ObserverType.AbnormalStateSetted:
                    foreach (var observer in observers)
                    {
                        observer.Value.AlteredStateSettedAction?.Invoke((AbnormalState)objects[0]);
                    }
                    break;
                case ObserverType.SummonRelease:
                    foreach (var observer in observers)
                    {
                        observer.Value.SummonReleaseAction?.Invoke();
                    }
                    break;
                case ObserverType.JoinedTeam:
                    foreach (var observer in observers)
                    {
                        observer.Value.JoinedTeamAction?.Invoke();
                    }
                    break;
                case ObserverType.LeavedTeam:
                    foreach (var observer in observers)
                    {
                        observer.Value.LeavedTeamAction?.Invoke();
                    }
                    break;
                default:
                    break;
            }
        }
        #endregion
        public void CheckShieldStatus(IEnumerable<AttackResult> attackList, ACreatureObject attacker)
        {
            foreach (var observer in m_attackCalculateObservers)
            {
                observer.Value.CheckShield(attackList, attacker);
            }
        }
        public bool CheckAttackerStatus(AttackStatus attackStatus)
        {
            foreach (var observer in m_attackCalculateObservers)
            {
                if (observer.Value.CheckAttackerStatus(attackStatus))
                    return true;
            }
            return false;
        }
        public bool CheckAttackerHitStatus(AttackStatus attackStatus)
        {
            foreach (var observer in m_attackCalculateObservers)
            {
                if (observer.Value.CheckAttackerHitStatus(attackStatus))
                    return true;
            }
            return false;
        }
        public bool CheckAttackStatus(AttackStatus attackStatus)
        {
            foreach (var observer in m_attackCalculateObservers)
            {
                if (observer.Value.CheckAttackStatus(attackStatus))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="physical">default true false => magical</param>
        /// <returns></returns>
        public float DamageMultiplier(bool physical = true)
        {
            float resultMulti = 1f;
            foreach (var observer in m_attackCalculateObservers)
            {
                if (physical) resultMulti *= observer.Value.PhysicalDamageMultiplier;
                else resultMulti *= observer.Value.MagicalDamageMultiplier;
            }
            return resultMulti;
        }
    }
}
