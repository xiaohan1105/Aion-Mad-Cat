using AiCore.Enums;
using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats;
using GameWorldServer.Tasks.Manager;
using MathCore;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Effects
{
    public class SkillEffect : AAionObject, IStatOwner
    {
        #region Variables
        protected SkillObject m_ownerSkill;
        protected SkillTemplate m_skillTemplate;
        protected ACreatureObject m_effector;
        protected ACreatureObject m_effected;
        protected ushort m_skillLevel;
        protected HashSet<AEffectTemplate> m_successEffects;
        protected SkillEffect m_subEffect;
        protected int m_remainTime;
        protected DateTime m_endTime;
        protected bool m_addedController;
        protected SimpleTask[] m_periodicActions;
        protected SimpleTask m_periodicCostAction;
        protected object[] m_reserved1;
        protected object[] m_reserved2;
        protected object[] m_reserved3;
        #endregion
        public override string Name => $"Obj: {ObjectId} skill_Id: {SkillTemplate.Id}_effector: {Effector?.Name} effected: {Effected?.Name}";
        public SkillObject OwnerSkill => m_ownerSkill;
        public SkillTemplate SkillTemplate => m_skillTemplate;
        public ItemTemplate ItemTemplate => m_ownerSkill.ItemTemplate;
        public ACreatureObject Effector => m_effector;
        public ACreatureObject Effected => m_effected;
        public HashSet<AEffectTemplate> SuccessEffects => m_successEffects;
        public SkillEffect SubEffect { get => m_subEffect; set => m_subEffect = value; }
        public EffectResultStatus EffectResultStatus { get; set; } = EffectResultStatus.Regular;
        public SkillEffectStatus SkillEffectStatus { get; set; } = SkillEffectStatus.None;
        public EffectMoveType EffectMoveType { get; set; } = EffectMoveType.Stumble;
        public DashState DashState { get; set; } = DashState.None;
        public ShieldType ShieldType { get; set; }
        public int Value { get; set; }
        public int HateValue { get; set; }
        public byte Signet { get; set; }
        public byte SignetLevel { get; set; }
        public ACreatureObject ShieldEffector { get; set; }
        public int ShieldDamage { get; set; }
        public ushort ShieldSkillId { get; set; }
        public int ReflectedDamage { get; set; }
        public ushort ReflectedSkillId { get; set; }
        public AttackStatus AttackStatus { get; set; } = AttackStatus.NormalHit;
        public AbnormalState AbnormalState { get; set; }
        public bool Sanctuary { get; set; }
        public ushort SkillId => (ushort)m_skillTemplate.Id;
        public ushort SkillLevel => m_skillLevel;
        public int RemainTime => m_remainTime;
        public DateTime EndTime => m_endTime;
        public Vector3F TargetLocation { get; set; }
        public byte TargetHeading { get; set; }
        public string SkillGroupName => SkillTemplate.GroupName == null ? SkillTemplate.Name : SkillTemplate.GroupName;
        public byte SkillChainCategoryLevel => SkillTemplate.ChainCategoryLevel;
        public bool IsActive => m_skillTemplate.IsActive;
        public bool IsCharge => m_skillTemplate.IsCharge;
        public bool IsMaintain => m_skillTemplate.IsMaintain;
        public bool IsPassive => m_skillTemplate.IsPassive;
        public bool IsProvoked => m_skillTemplate.IsProvoked;
        public bool IsToggle => m_skillTemplate.IsToggle;

        public SkillEffect(uint objectId, SkillObject ownerSkill, SkillTemplate template, ACreatureObject effector, ACreatureObject effected, ushort skillLevel) : base(objectId)
        {
            m_ownerSkill = ownerSkill;
            m_skillTemplate = template;
            m_effector = effector;
            m_effected = effected;
            m_skillLevel = skillLevel;
            m_successEffects = new HashSet<AEffectTemplate>(m_skillTemplate.Effects.Count);
            m_periodicActions = new SimpleTask[m_skillTemplate.Effects.Count];
            m_reserved1 = new object[m_skillTemplate.Effects.Count];
            m_reserved2 = new object[m_skillTemplate.Effects.Count];
            m_reserved3 = new object[m_skillTemplate.Effects.Count];
        }

        public SkillEffect Initialize()
        {
            foreach (var template in m_skillTemplate.Effects)
            {
                template.Calculate(this);
            }

            if (m_successEffects.Count == 0)
            {
                EffectMoveType = EffectMoveType.Resist;
                switch (SkillTemplate.Type)
                {
                    case SkillType.Physical:
                        if (AttackStatus == AttackStatus.Critical)
                            AttackStatus = AttackStatus.CriticalDodge;
                        else
                            AttackStatus = AttackStatus.Dodge;
                        break;
                    case SkillType.Magical:
                        if (AttackStatus == AttackStatus.Critical)
                            AttackStatus = AttackStatus.CriticalResist;
                        else
                            AttackStatus = AttackStatus.Resist;
                        break;
                    default:
                        break;
                }
            }

            switch (AttackStatus.GetBaseStatus())
            {
                case AttackStatus.Dodge:
                    SkillEffectStatus = SkillEffectStatus.Dodge;
                    break;
                case AttackStatus.Parry:
                    if (SkillEffectStatus == SkillEffectStatus.None)
                        SkillEffectStatus = SkillEffectStatus.Parry;
                    break;
                case AttackStatus.Block:
                    if (SkillEffectStatus == SkillEffectStatus.None)
                        SkillEffectStatus = SkillEffectStatus.Block;
                    break;
                case AttackStatus.Resist:
                    SkillEffectStatus = SkillEffectStatus.Resist;
                    break;
                default:
                    break;
            }
            return this;
        }
        /// <summary>
        /// Damage / Heal values
        /// </summary>
        public void SetReserved1(byte order, object @object)
        {
            if(order - 1 < m_reserved1.Length)
                m_reserved1[order - 1] = @object;
        }
        /// <summary>
        /// Stat function bonuses
        /// </summary>
        public void SetReserved2(byte order, object @object)
        {
            if (order - 1 < m_reserved2.Length)
                m_reserved2[order - 1] = @object;
        }
        /// <summary>
        /// Observers
        /// </summary>
        public void SetReserved3(byte order, object @object)
        {
            if (order - 1 < m_reserved3.Length)
                m_reserved3[order - 1] = @object;
        }
        /// <summary>
        /// Damage / Heal values
        /// </summary>
        public object GetReserved1(byte order)
        {
            if (order - 1 < m_reserved1.Length)
                return m_reserved1[order - 1];
            return null;
        }
        /// <summary>
        /// Stat function bonuses
        /// </summary>
        public object GetReserved2(byte order)
        {
            if (order - 1 < m_reserved2.Length)
                return m_reserved2[order - 1];
            return null;
        }
        /// <summary>
        /// Observers
        /// </summary>
        public object GetReserved3(byte order)
        {
            if (order - 1 < m_reserved3.Length)
                return m_reserved3[order - 1];
            return null;
        }
        public void ApplyEffect()
        {
            if (HateValue != 0)
            {
                m_effected.AttackController.AddHatePoint(Effector, HateValue);
            }
            if (m_successEffects.Count == 0)
                return;

            foreach (var template in m_successEffects)
            {
                if (m_effected != null && m_effected.CreatureStats.AlreadyDespawn) continue;
                template.ApplyEffect(this);
            }
        }
        public void AddToEffectedContoller()
        {
            if (!m_addedController && !m_effected.CreatureStats.AlreadyDespawn)
            {
                m_effected.EffectController.AddEffect(this);
                m_addedController = true;
            }
        }
        public void StartEffect()
        {
            if (m_successEffects.Count == 0) return;

            bool hasHeal = false;
            int remainTmp;
            foreach (var template in m_successEffects)
            {
                template.StartEffect(this);
                if (template.EffectType.IsHeal()) hasHeal = true;
                remainTmp = template.Remain2 + template.Remain1 * m_skillLevel;
                if (template.RandomTime > 0) remainTmp -= Utility.Random.Next(template.RandomTime);
                m_remainTime = m_remainTime > remainTmp ? m_remainTime : remainTmp;
            }

            StartPeriodicCostTask();

            if (m_remainTime > 86400000) m_remainTime = 86400000;

            if (Effected is PlayerObject playerEffected)
            {
                playerEffected.PlayerStats.UpdateStatInfo();
            }

            if (IsToggle && Effector is PlayerObject playerEffector)
            {
                playerEffector.PlayerController.OnToggleSkillUse(m_skillTemplate, true);
            }

            m_effected.EffectController.OnStartEffect(this);

            if (Effector is PlayerObject && hasHeal)
            {
                m_effected.ObserverController.NotifyHealObservers(Effected);
                m_effected.ObserverController.NotifyHealedObservers(Effector);
                if (m_effected is NpcObject)
                    m_effected.CreatureController.CreatureAi.OnUserEvent(CreatureAiUserEvent.HealedByUser, AiEnv.OnHealedByUserEvent(m_effected, m_effector as PlayerObject));
            }
            if (m_remainTime > 0)
            {
                m_endTime = DateTime.Now.AddMilliseconds(m_remainTime);

                EffectTaskManager.Instance.Add(this);
            }
        }
        public void AddPeriodicCostTask(SkillCostParameter type, int checktime, int costValue)
        {
            m_periodicCostAction = ThreadPoolManager.Schedule($"{Name}_{type}_periodic_cost", () =>
            {
                switch (type)
                {
                    case SkillCostParameter.HP:
                        Effected.CreatureStats.ReduceHealthPoint(costValue);
                        break;
                    case SkillCostParameter.HP_Ratio:
                        Effected.CreatureStats.ReduceHealthPoint(costValue, null, true);
                        break;
                    case SkillCostParameter.MP:
                        Effected.CreatureStats.ReduceManaPoint(costValue);
                        break;
                    case SkillCostParameter.MP_Ratio:
                        Effected.CreatureStats.ReduceManaPoint(costValue, true);
                        break;
                    case SkillCostParameter.DP:
                        if (Effected is PlayerObject player)
                            player.PlayerStats.ReductDamagePoint(costValue);
                        break;
                    default:
                        break;
                }
            }, checktime, checktime, false);
        }
        public void AddPeriodicTask(byte order, Action action, int checktime, int delay = 0)
        {
            if (m_periodicActions.Length > (order - 1))
                m_periodicActions[order - 1] = ThreadPoolManager.Schedule($"{Name}_{order}_periodic", action, delay, checktime, false);
        }
        public void StartPeriodicCostTask()
        {
            if (!m_periodicCostAction?.Activated ?? false)
                m_periodicCostAction?.Activate();
        }
        public void StartPeriodicTask(byte order)
        {
            if (m_periodicActions.Length > (order - 1))
            {
                if(!m_periodicActions[order - 1]?.Activated ?? false)
                    m_periodicActions[order - 1]?.Activate();
            }
        }
        public void RemovePeriodicTask(byte order)
        {
            if (m_periodicActions.Length > (order - 1))
            {
                m_periodicActions[order - 1]?.Deactivate();
                m_periodicActions[order - 1] = null;
            }
        }
        public void EndEffect()
        {
            EffectTaskManager.Instance.Remove(this);

            m_periodicCostAction?.Deactivate();

            foreach (var template in m_successEffects)
            {
                template.EndEffect(this);
                RemovePeriodicTask(template.Order);
            }
            m_effected.EffectController.RemoveEffect(this);
            m_effected.EffectController.OnEndEffect(this);

            if (Effected is PlayerObject playerEffected)
            {
                playerEffected.PlayerStats.UpdateStatInfo();
            }

            if (IsToggle && Effector is PlayerObject playerEffector)
            {
                playerEffector.PlayerController.OnToggleSkillUse(m_skillTemplate, false);
            }
        }
    }
}
