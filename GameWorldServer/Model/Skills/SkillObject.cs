using AiCore.Enums;
using Common.Helpers;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Factories;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using GameWorldServer.Tasks.Manager;
using MathCore;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.Skills
{
    public class SkillObject : ICasteable, IStatOwner
    {
        #region Variables
        public readonly SkillTemplate Template;
        public readonly ACreatureObject Effector;
        public readonly ItemTemplate ItemTemplate;
        public readonly ushort SkillLevel;
        protected readonly uint m_targetObjectId;
        protected bool m_cancelled;
        protected ActionObserver m_moveObs;
        protected bool m_charged;
        protected short m_skinId;
        #region Targets
        protected ACreatureObject m_firstTarget;
        protected HashSet<ACreatureObject> m_targets;
        protected HashSet<SkillEffect> m_targetEffects;
        #endregion
        protected int m_skillCost;
        protected int m_delayTime;
        protected ushort m_castingDelay;
        protected long m_startCastTime;
        protected DateTime m_endCastTime;
        protected short m_hitTime;
        protected Vector3F m_targetLocation;
        protected bool m_multiCasting;
        protected SkillChildType m_skillChildType = SkillChildType.Regular;
        protected DashState m_dashState = DashState.None;
        #endregion
        #region Properties
        public uint ObjectId => Effector.ObjectId;
        public ACreatureObject FirstTargetObject => m_firstTarget;
        public HashSet<ACreatureObject> TargetObjects => m_targets;
        public uint FirstTargetObjectId => m_firstTarget?.ObjectId ?? 0;
        public HashSet<SkillEffect> TargetEffects => m_targetEffects;
        public int DelayTime => m_delayTime;
        public ushort CastingTime => m_castingDelay;
        public long StartCastTime => m_startCastTime;
        public DateTime EndCastTime => m_endCastTime;
        public short HitTime => m_hitTime;
        public short SkinId => m_skinId;
        public Vector3F TargetLocation { get => m_targetLocation; set => m_targetLocation = value; }
        public bool MultiCasting { get => m_multiCasting; set => m_multiCasting = value; }
        public bool Charged { get => m_charged; set => m_charged = value; }
        public byte TargetHeading { get; set; }
        public SkillChildType SkillChildType => m_skillChildType;
        public DashState DashState => m_dashState;
        public bool IsActive => Template.IsActive;
        public bool IsCharge => Template.IsCharge;
        public bool IsMaintain => Template.IsMaintain;
        public bool IsPassive => Template.IsPassive;
        public bool IsProvoked => Template.IsProvoked;
        public bool IsToggle => Template.IsToggle;
        #endregion
        public byte TargetType { get; private set; }

        public SkillObject(SkillTemplate template, ACreatureObject effector, uint targetObjectId, ushort skillLevel, byte targetType, Vector3F targetLocation, short hitTime, short skinId = 0, IEnumerable<ACreatureObject> targets = null, ItemTemplate itemTemplate = null)
        {
            Template = template;
            Effector = effector;
            m_targetObjectId = targetObjectId;
            SkillLevel = skillLevel;
            TargetType = targetType;
            m_targetLocation = targetLocation == default ? Vector3F.Zero : targetLocation;
            m_hitTime = hitTime;
            m_skinId = skinId;
            m_castingDelay = Template.CastingDelay;
            m_delayTime = (int)((Template.DelayTime + Template.DelayTimeLv * SkillLevel) / 100f);
            m_multiCasting = false;
            if (targets != null) m_targets = new HashSet<ACreatureObject>(targets);
            else m_targets = new HashSet<ACreatureObject>();
            ItemTemplate = itemTemplate;
            m_targetEffects = new HashSet<SkillEffect>();
        }

        public virtual bool UseSkill(bool noAnim = false)
        {
            if (!CanUseSkill() && !Template.CanUseSkill(this))
            {
                return false;
            }

            if (Template.AddWpnRange)//TODO remove
                Effector.CreatureStats.AddStatSingle(this, new StatAddFunction(StatType.AttackRange, 1, true));

            if (!CalculateTargets())
            {
                if (Template.AddWpnRange)
                    Effector.CreatureStats.RemoveStat(this);
                return false;
            }

            CalculateSkillCastingTime();

            if (!IsProvoked && !IsPassive)
                Effector.ObserverController.NotifySkillUseObservers(this);

            Effector.CreatureController.CastingObject = this;
            m_cancelled = false;
            m_charged = false;
            if (!noAnim)
            {
                if (!IsProvoked && !IsPassive)
                    Effector.CreatureController.OnCasting(this);
            }
            else
            {
                EndCast();
                return true;
            }

            m_startCastTime = Utility.CurrentUnixMillisec;

            if (m_castingDelay > 0) Schedule();
            else EndCast();

            return true;
        }
        public void CancelCast()
        {
            m_cancelled = true;
            Effector.CreatureController.OnCancelCasting(this);
            if (m_moveObs != null)
                Effector.ObserverController.RemoveObserver(m_moveObs);
            CastingTaskManager.Instance.Remove(this);
        }
        protected bool TargetRestrictions(ACreatureObject target)
        {
            if (Template.TargetValidstatus1 != AbnormalState.None && !target.EffectController.IsAbnormalState(Template.TargetValidstatus1)) return false;
            if (Template.TargetValidstatus2 != AbnormalState.None && !target.EffectController.IsAbnormalState(Template.TargetValidstatus2)) return false;
            if (Template.TargetValidstatus3 != AbnormalState.None && !target.EffectController.IsAbnormalState(Template.TargetValidstatus3)) return false;
            if (Template.TargetValidstatus4 != AbnormalState.None && !target.EffectController.IsAbnormalState(Template.TargetValidstatus4)) return false;
            if (Template.TargetValidstatus5 != AbnormalState.None && !target.EffectController.IsAbnormalState(Template.TargetValidstatus5)) return false;
            if (Template.TargetSpeciesRestriction != Race.None && target.Race != Template.TargetSpeciesRestriction && Template.TargetSpeciesRestriction != Race.All && (Template.TargetSpeciesRestriction == Race.PlayableAny && !(target is PlayerObject))) return false;//TODO Msg
            switch (Template.TargetRelationRestriction)
            {
                case TargetRelationRestriction.Friend:
                    if (!Effector.IsFriend(target) && !target.IsFriend(Effector)) return false;
                    break;
                case TargetRelationRestriction.Enemy:
                    if (!Effector.IsEnemy(target) && !target.IsEnemy(Effector)) return false;
                    break;
                case TargetRelationRestriction.Neutral:
                    if (!Effector.Tribe.IsNeutral(target.Tribe) && !target.Tribe.IsNeutral(Effector.Tribe)) return false;
                    break;
                case TargetRelationRestriction.Friend_neutral:
                    if (!Effector.IsFriend(target) && !target.IsFriend(Effector) && !Effector.Tribe.IsNeutral(target.Tribe)) return false;
                    break;
                case TargetRelationRestriction.Enemy_neutral:
                    if (!Effector.IsEnemy(target) && !target.IsEnemy(Effector) && !Effector.Tribe.IsNeutral(target.Tribe)) return false;
                    break;
                case TargetRelationRestriction.MyParty:
                    if (Effector is PlayerObject && !(((PlayerObject)Effector).PlayerParty?.ContainsMember(target.ObjectId) ?? true)) return false;
                    else if (Effector is NpcObject && !(((NpcObject)Effector).Party?.ContainsMember(target.ObjectId) ?? true)) return false;
                    break;
                case TargetRelationRestriction.MyAlliance:
                    if (Effector is PlayerObject && !(((PlayerObject)Effector).PlayerParty?.Alliance?.ContainsMember(target.ObjectId) ?? true)) return false;
                    break;
                case TargetRelationRestriction.MyGuild:
                    if (Effector is PlayerObject && !(((PlayerObject)Effector).Guild?.ContainsOnlineMember(target.ObjectId) ?? true)) return false;
                    break;
                default:
                    break;
            }
            return true;
        }
        protected bool CalculateTargets()
        {
            SetFirstTarget();
            switch (Template.TargetRange)
            {
                case TargetRange.OnlyOne:
                    var target = Effector.Target;
                    if (m_firstTarget == null)
                    {
                        if (target == null) return false;
                        if (target is ACreatureObject)
                        {
                            m_firstTarget = (ACreatureObject)target;
                        }
                    }
                    return TargetRestrictions(m_firstTarget);
                case TargetRange.Party:
                    if(Effector is PlayerObject)
                    {
                        var party = ((PlayerObject)Effector).PlayerParty;
                        if(party != null)
                        {
                            foreach (var member in party.OnlineMembers)
                            {
                                if (TargetRestrictions(member.Object))
                                    m_targets.Add(member.Object);
                            }
                        }
                    }
                    break;
                case TargetRange.Alliance:
                    if (Effector is PlayerObject)
                    {
                        if (((PlayerObject)Effector).InAlliance)
                        {
                            foreach (var member in ((PlayerObject)Effector).PlayerParty.Alliance.OnlineMembers)
                            {
                                if (TargetRestrictions(member.Object))
                                    m_targets.Add(member.Object);
                            }
                        }
                    }
                    break;
                case TargetRange.Guild:
                    if (Effector is PlayerObject)
                    {
                        if (((PlayerObject)Effector).Guild != null)
                        {
                            foreach (var member in ((PlayerObject)Effector).Guild.OnlineMembers)
                            {
                                if (TargetRestrictions(member.Player))
                                    m_targets.Add(member.Player);
                            }
                        }
                    }
                    break;
                case TargetRange.Area:
                    float range = Template.TargetRangeOpt1;
                    float angle = Template.TargetRangeOpt2;
                    float altitude = Template.TargetRangeOpt3;
                    var dir = Template.TargetRangeOpt4;
                    switch (Template.TargetRangeAreaType)
                    {
                        case TargetRangeAreaType.FireBall:
                            Effector.NearbyList.DoOnAllCreatures(obj =>
                            {
                                if (MathF.Abs(Effector.WorldPosition.Z - obj.WorldPosition.Z) <= altitude && GameMathHelper.IsIn3dRange(Effector, obj, range))
                                {
                                    if (TargetRestrictions(obj))
                                        m_targets.Add(obj);
                                }
                                if (Template.TargetMaxCount != 0 && Template.TargetMaxCount < m_targets.Count) return false;
                                return true;
                            });
                            break;
                        case TargetRangeAreaType.Firestorm:
                            Effector.NearbyList.DoOnAllCreatures(obj =>
                            {
                                if (MathF.Abs(Effector.WorldPosition.Z - obj.WorldPosition.Z) <= altitude && GameMathHelper.IsInAngle(Effector, obj, range, angle))
                                {
                                    if (TargetRestrictions(obj))
                                        m_targets.Add(obj);
                                }
                                if (Template.TargetMaxCount != 0 && Template.TargetMaxCount < m_targets.Count) return false;
                                return true;
                            });
                            break;
                        case TargetRangeAreaType.LightningBolt:
                            Effector.NearbyList.DoOnAllCreatures(obj =>
                            {
                                if (MathF.Abs(Effector.WorldPosition.Z - obj.WorldPosition.Z) <= altitude && GameMathHelper.IsInAngle(Effector, obj, range, angle, dir))
                                {
                                    if (TargetRestrictions(obj))
                                        m_targets.Add(obj);
                                }
                                if (Template.TargetMaxCount != 0 && Template.TargetMaxCount < m_targets.Count) return false;
                                return true;
                            });
                            break;
                        default:
                            return false;
                    }
                    break;
                case TargetRange.Point:
                case TargetRange.Point_Area:
                    Effector.NearbyList.DoOnAllCreatures(obj =>
                    {
                        if (GameMathHelper.IsInRange(Effector, obj, Template.FirstTargetValidDistance))
                        {
                            if (TargetRestrictions(obj))
                                m_targets.Add(obj);
                        }
                        if (Template.TargetMaxCount != 0 && Template.TargetMaxCount < m_targets.Count) return false;
                        return true;
                    });
                    break;
                case TargetRange.Party_WithPet:
                    if (Effector is PlayerObject)
                    {
                        var party = ((PlayerObject)Effector).PlayerParty;
                        if (party != null)
                        {
                            foreach (var member in party.OnlineMembers)
                            {
                                if (TargetRestrictions(member.Object))
                                    m_targets.Add(member.Object);
                                if (member.Object.PlayerController.Summon != null && TargetRestrictions(member.Object.PlayerController.Summon))
                                    m_targets.Add(member.Object.PlayerController.Summon);
                            }
                        }
                    }
                    break;
                case TargetRange.Alliance_WithPet:
                    if (Effector is PlayerObject)
                    {
                        if (((PlayerObject)Effector).InAlliance)
                        {
                            foreach (var member in ((PlayerObject)Effector).PlayerParty.Alliance.OnlineMembers)
                            {
                                if (TargetRestrictions(member.Object))
                                    m_targets.Add(member.Object);
                                if (member.Object.PlayerController.Summon != null && TargetRestrictions(member.Object.PlayerController.Summon))
                                    m_targets.Add(member.Object.PlayerController.Summon);
                            }
                        }
                    }
                    break;
                default:
                    return false;
            }
            return true;
        }
        protected void SetFirstTarget()
        {
            switch (Template.FirstTarget)
            {
                case FirstTarget.Me:
                    m_firstTarget = Effector;
                    break;
                case FirstTarget.Target:
                    if (Effector.NearbyList.Contains(m_targetObjectId))
                    {
                        var target = Effector.NearbyList[m_targetObjectId];
                        if (target is ACreatureObject && Template.FirstTargetValidDistance == 0 || GameMathHelper.GetDistance(Effector, target) <= Template.FirstTargetValidDistance)
                            m_firstTarget = (ACreatureObject)target;
                    }
                    else if (Effector.ObjectId == m_targetObjectId)
                    {
                        m_firstTarget = Effector;
                    }
                    break;
                case FirstTarget.TargetOrMe:
                    if (!Effector.NearbyList.Contains(m_targetObjectId))
                    {
                        m_firstTarget = Effector;
                    }
                    else
                    {
                        var target = Effector.NearbyList[m_targetObjectId];
                        if (target is ACreatureObject && Template.FirstTargetValidDistance == 0 || GameMathHelper.GetDistance(Effector, target) <= Template.FirstTargetValidDistance)
                        {
                            m_firstTarget = (ACreatureObject)target;
                        }
                    }
                    break;
                case FirstTarget.Point:
                    if (Template.FirstTargetValidDistance == 0 || MathHelper.GetDistance(Effector.WorldPosition.Position, m_targetLocation) <= Template.FirstTargetValidDistance)
                    {
                        m_firstTarget = Effector;
                    }
                    break;
                case FirstTarget.MyPet:
                    if (Effector is PlayerObject && ((PlayerObject)Effector).PlayerController.Summon != null)
                    {
                        if (Template.FirstTargetValidDistance == 0 || GameMathHelper.GetDistance(Effector, ((PlayerObject)Effector).PlayerController.Summon) <= Template.FirstTargetValidDistance)
                        {
                            m_firstTarget = ((PlayerObject)Effector).PlayerController.Summon;
                        }
                    }
                    break;
                case FirstTarget.Target_MyParty_NonVisible:
                    if (Effector is PlayerObject)
                    {
                        var player = Effector as PlayerObject;
                        if (player.InParty)
                        {
                            m_firstTarget = player.PlayerParty.GetMember(m_targetObjectId)?.Object ?? null;
                        }
                    }
                    break;
                default:
                    break;
            }
        }
        protected bool CanUseSkill()
        {
            if (!CheckCost())
            {
                return false;
            }
            return true;
        }
        protected bool CheckCost()
        {
            m_skillCost = Template.CostEnd + Template.CostEndLv * SkillLevel;
            m_skillCost = Effector.CreatureStats.GetStat(StatType.BoostSkillCost, m_skillCost).Value;
            switch (Template.CostParameter)
            {
                case SkillCostParameter.HP:
                    return Effector.CreatureStats.HealthPoint > m_skillCost;
                case SkillCostParameter.HP_Ratio:
                    return Effector.CreatureStats.HealthPercent > m_skillCost;
                case SkillCostParameter.MP:
                    return Effector.CreatureStats.ManaPoint > m_skillCost;
                case SkillCostParameter.MP_Ratio:
                    return Effector.CreatureStats.ManaPercent > m_skillCost;
                case SkillCostParameter.DP:
                    if (Effector is PlayerObject player)
                    {
                        m_skillCost = Template.CostDp == 0 ? m_skillCost : Template.CostDp;
                        return player.PlayerStats.DamagePoint > m_skillCost;
                    }
                    return false;
                default:
                    return false;
            }
        }
        protected void CalculateSkillCastingTime()
        {
            if (IsCharge && Template.ChargeSetName != null && DataManager.Instance.SkillCharges.Contains(Template.ChargeSetName))
            {
                var charge = DataManager.Instance.SkillCharges[Template.ChargeSetName];
                m_castingDelay = (ushort)(charge.ChargeTime1 + charge.ChargeTime2 + charge.ChargeTime3);
            }
            m_castingDelay = (ushort)MathF.Round(m_castingDelay * Effector.CreatureStats.GetCastingSpeedWithSubType(Template.SubType));
            if (m_castingDelay < 0) m_castingDelay = 0;
        }
        protected void Schedule()
        {
            m_endCastTime = DateTime.Now.AddMilliseconds(m_castingDelay);
            Effector.ObserverController.AddObserver(m_moveObs = ActionObserver.CreateMoveAction(() =>
            {
                if (!Template.MoveCasting) Effector.CreatureController.CancelCast();
            }));
            CastingTaskManager.Instance.Add(this);
        }
        public void EndCast()
        {
            if (IsCharge)
            {
                CastingTaskManager.Instance.Remove(this); 
                if (m_moveObs != null)
                    Effector.ObserverController.RemoveObserver(m_moveObs);
                Effector.CreatureController.CastingObject = null;
                if (!m_charged)
                {
                    var charge = DataManager.Instance.SkillCharges[Template.ChargeSetName];
                    if (charge.SkillName3 != null)
                    {
                        Effector.CreatureController.UseChargeSkill(this, charge.SkillName3);
                        return;
                    }
                    if (charge.SkillName2 != null)
                    {
                        Effector.CreatureController.UseChargeSkill(this, charge.SkillName2);
                        return;
                    }
                    if (charge.SkillName1 != null)
                    {
                        Effector.CreatureController.UseChargeSkill(this, charge.SkillName1);
                        return;
                    }
                }
                else
                {
                    return;
                }
            }
            EndSkillCast();
        }
        public bool EndSkillCast(bool showMsg = true)
        {
            CastingTaskManager.Instance.Remove(this);
            if (m_moveObs != null)
                Effector.ObserverController.RemoveObserver(m_moveObs);

            if (Template.AddWpnRange)
                Effector.CreatureStats.RemoveStat(this);

            if (m_cancelled)
            {
                CancelCast();
                m_cancelled = false;
                return false;
            }

            Effector.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Casted, AiEnv.Default(Effector));

            Effector.CreatureController.CastingObject = null;
            m_cancelled = false;

            SetDashState();

            RestoreCost();

            SetDelayTime();

            SetChainSkill();

            if (m_hitTime > 0)
            {
                ThreadPoolManager.Schedule($"Skill_{Effector.ObjectId}_{Template.Id}", () => ApplyTargetEffects(), m_hitTime);
            }
            else ApplyTargetEffects();

            if (!IsProvoked && !IsPassive && showMsg)
            {
                if (showMsg) Effector.CreatureController.OnEndCasting(this);
                Effector.ObserverController.NotifySkillEndObservers(this);
            }
            return true;
        }
        private void SetDashState()
        {
            SkillEffect targetEffect;
            if (Template.TargetRange == TargetRange.OnlyOne)
            {
                targetEffect = TargetEffectInitialize(m_firstTarget);
                if (targetEffect.DashState != DashState.None)
                    m_dashState = targetEffect.DashState;
            }
            else
            {
                foreach (var target in m_targets)
                {
                    targetEffect = TargetEffectInitialize(target);
                    if (targetEffect.DashState != DashState.None)
                        m_dashState = targetEffect.DashState;
                }
            }
        }
        private void RestoreCost()
        {
            switch (Template.CostParameter)
            {
                case SkillCostParameter.HP:
                    Effector.CreatureStats.ReduceHealthPoint(m_skillCost, Effector);
                    if (Template.CostTime != 0)
                    {

                    }
                    break;
                case SkillCostParameter.HP_Ratio:
                    Effector.CreatureStats.ReduceHealthPoint(m_skillCost, Effector);//TODO Percent
                    if (Template.CostTime != 0)
                    {

                    }
                    break;
                case SkillCostParameter.MP:
                    Effector.CreatureStats.ReduceManaPoint(m_skillCost);
                    break;
                case SkillCostParameter.MP_Ratio:
                    Effector.CreatureStats.ReduceManaPoint(m_skillCost);//TODO Percent
                    if (Template.CostTime != 0)
                    {

                    }
                    break;
                case SkillCostParameter.DP:
                    if (Effector is PlayerObject playerEffector)
                    {
                        playerEffector.PlayerStats.ReductDamagePoint(m_skillCost);
                        if (Template.CostTime != 0)
                        {

                        }
                    }
                    break;
            }
            #region Familiar Cost
            if (Template.IsFamiliarSkill && Effector is PlayerObject player)
            {
                var template = player.FamiliarList.ActiveFailiar?.FamiliarTemplate ?? null;
                if (template != null)
                {
                    if (template.FamiliarSkill01 == Template.Name)
                    {
                        player.FamiliarSkillPoint -= template.UseFamiliarSkill01Energy;
                    }
                    else if (template.FamiliarSkill02 == Template.Name)
                    {
                        player.FamiliarSkillPoint -= template.UseFamiliarSkill02Energy;
                    }
                    player.PlayerController.OnUpdateFamiliarSkillPoint();
                }
            }
            #endregion
        }
        private void SetDelayTime()
        {
            if (Effector is PlayerObject player)
            {
                if (m_multiCasting && player.SkillList.ChainSkillList.GetChainCount(Effector as PlayerObject, Template.DelayId, Template.ChainCategoryName) > 0)
                {
                    return;
                }
                int delayTime = Template.DelayTime;
                if (Template.DelayTimeLv != 0) delayTime += Template.DelayTimeLv * SkillLevel;
                player.SkillList.SetDelay(Template.DelayId, DateTime.Now.AddMilliseconds(delayTime * 100));
            }
        }
        private void SetChainSkill()
        {
            if (Template.ChainCategoryName != null)
            {
                if (Template.ChainSkillProb2 >= Utility.Random.Next(100))
                {
                    m_skillChildType = SkillChildType.Success;
                    if (Effector is PlayerObject player) player.SkillList.ChainSkillList.AddChainSkill(Template.ChainCategoryName, m_multiCasting);
                }
                else m_skillChildType = SkillChildType.Faild;
            }
        }
        private SkillEffect TargetEffectInitialize(ACreatureObject effected)
        {
            var result = EffectFactory.CreateEffect(this, effected).Initialize();
            if (result != null)
            {
                m_targetEffects.Add(result);
                if (Template.CostTime != 0 && Template.CostToggle != 0)
                {
                    result.AddPeriodicCostTask(Template.CostParameter, Template.CostTime, Template.CostToggle);
                }
            }
            return result;
        }
        private void ApplyTargetEffects()
        {
            int resistCount = 0;
            foreach (var effect in m_targetEffects)
            {
                effect.ApplyEffect();
                if (effect.AttackStatus.GetBaseStatus() == AttackStatus.Resist || effect.AttackStatus.GetBaseStatus() == AttackStatus.Dodge) resistCount++;
            }
            if (resistCount != m_targetEffects.Count && Template.PenaltySkillSucc != null)
            {
                var skill = SkillService.GetSkill(Effector, Template.PenaltySkillSucc, m_firstTarget?.ObjectId ?? 0);
                skill.CalculateTargets();
                skill.EndSkillCast(Template.PenaltySkillSuccMsg);
            }
        }
    }
}
