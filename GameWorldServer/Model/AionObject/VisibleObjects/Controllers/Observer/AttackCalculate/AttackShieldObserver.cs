using Common.Utilities;
using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate
{
    public class AttackShieldObserver : AttackCalculateObserver
    {
        #region Variables
        protected SkillEffect m_effect;
        protected int m_hitValue;
        protected int m_hitDelta;
        protected int m_totalHitValue;
        protected byte m_hitCount;
        protected bool m_percent;
        protected ShieldType m_shieldType;
        protected EffectType m_effectAction;
        protected HitType m_hitType;
        protected short m_probMax;
        protected short m_probMin;
        #region ConvertHeal
        protected HealType m_healType;
        protected bool m_hitPercent;
        #endregion
        #region Reflector, Protector
        protected byte m_minRadius;
        protected byte m_maxRadius;
        #endregion
        #endregion
        protected AttackShieldObserver() : base()
        {

        }
        public static AttackShieldObserver CreateConvertHealShield(SkillEffect effect, EffectType effectAction, HealType healType, HitType hitType, int hitValue, int totalHitValue, short probMax = 1000, short probMin = 0, bool hitPercent = false, bool percent = false) => new AttackShieldObserver
        {
            m_effect = effect,
            m_healType = healType,
            m_effectAction = effectAction,
            m_hitType = hitType,
            m_hitValue = hitValue,
            m_totalHitValue = totalHitValue,
            m_probMax = probMax,
            m_probMin = probMin,
            m_hitPercent = hitPercent,
            m_percent = percent,

            m_shieldType = ShieldType.ConvertHeal,
        };
        public static AttackShieldObserver CreateReflectorShield(SkillEffect effect, EffectType effectAction, HitType hitType, int hitValue, int totalHitValue, byte maxRadius, byte minRadius = 0, short probMax = 1000, short probMin = 0) => new AttackShieldObserver
        {
            m_effect = effect,
            m_effectAction = effectAction,
            m_hitType = hitType,
            m_hitValue = hitValue,
            m_totalHitValue = totalHitValue,
            m_maxRadius = maxRadius,
            m_minRadius = minRadius,
            m_probMax = probMax,
            m_probMin = probMin,

            m_shieldType = ShieldType.Reflector,
        };
        public static AttackShieldObserver CreateProtectShield(SkillEffect effect, EffectType effectAction, HitType hitType, int hitValue, int totalHitValue, byte maxRadius, bool percent = false, short probMax = 1000, short probMin = 0) => new AttackShieldObserver
        {
            m_effect = effect,
            m_effectAction = effectAction,
            m_hitType = hitType,
            m_hitValue = hitValue,
            m_totalHitValue = totalHitValue,
            m_maxRadius = maxRadius,
            m_percent = percent,
            m_probMax = probMax,
            m_probMin = probMin,

            m_shieldType = ShieldType.Protect,
        };
        public static AttackShieldObserver CreateShield(SkillEffect effect, EffectType effectAction, HitType hitType, int hitValue, int hitDelta, int totalHitValue, byte maxRadius, bool percent = false, short probMax = 1000, short probMin = 0) => new AttackShieldObserver
        {
            m_effect = effect,
            m_effectAction = effectAction,
            m_hitType = hitType,
            m_hitValue = hitValue,
            m_hitDelta = hitDelta,
            m_totalHitValue = totalHitValue,
            m_maxRadius = maxRadius,
            m_percent = percent,
            m_probMax = probMax,
            m_probMin = probMin,

            m_shieldType = ShieldType.Shield,
        };
        public override void CheckShield(IEnumerable<AttackResult> attackList, ACreatureObject attacker)
        {
            int originalDamage;
            int absorbedDamage;
            foreach (var attackResult in attackList)
            {
                if (attackResult.AttackStatus.GetBaseStatus() == AttackStatus.Dodge || attackResult.AttackStatus.GetBaseStatus() == AttackStatus.Resist)
                    continue;

                if (m_hitType != HitType.EveryHit && m_hitType != attackResult.HitType)
                {
                    continue;
                }

                if (Utility.ProbabilityInterval(m_probMin, m_probMax, 1000)) 
                    continue;

                originalDamage = attackResult.Damage;
                absorbedDamage = originalDamage;
                switch (m_shieldType)
                {
                    case ShieldType.ConvertHeal:
                        absorbedDamage = absorbedDamage >= m_totalHitValue ? m_totalHitValue : absorbedDamage;
                        m_totalHitValue -= absorbedDamage;
                        attackResult.Damage = originalDamage - absorbedDamage;
                        attackResult.ShieldType = m_shieldType;

                        int healValue = 0;

                        if (m_hitPercent)
                            healValue = (int)(originalDamage * m_hitValue / 100f);
                        else
                            healValue = m_hitValue;

                        switch (m_healType)
                        {
                            case HealType.HP:
                                m_effect.Effected.CreatureStats.IncreaseHealthPoint(StatAction.Damage, healValue, m_effect.SkillId, m_effectAction);
                                break;
                            case HealType.MP:
                                m_effect.Effected.CreatureStats.IncreaseManaPoint(StatAction.HealMp, healValue, m_effect.SkillId, m_effectAction);
                                break;
                            case HealType.DP://TODO
                                break;
                            case HealType.FP://TODO
                                break;
                        }
                        if (m_totalHitValue <= 0)
                            m_effect.EndEffect();

                        break;
                    case ShieldType.Reflector:
                        if (m_minRadius != 0 && GameMathHelper.IsIn3dRange(attacker, m_effect.Effected, m_minRadius))
                            continue;

                        if(GameMathHelper.IsIn3dRange(attacker, m_effect.Effected, m_maxRadius))
                        {
                            int reflectedDamage = (int)(originalDamage * m_totalHitValue / 100f);
                            int reflectedHit = Math.Max(reflectedDamage, m_hitValue);

                            attackResult.ShieldType = m_shieldType;
                            attackResult.ReflectedDamage = reflectedHit;
                            attackResult.ReflectedSkillId = m_effect.SkillId;

                            attacker.AttackController.OnAttacked(m_effect.Effected, reflectedHit, m_effect.SkillTemplate.Type);

                            if (m_effect.Effected is PlayerObject)
                                ((PlayerObject)m_effect.Effected).PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_SKILL_PROC_EFFECT_OCCURRED(m_effect.SkillTemplate.Description.AionId));

                        }
                        break;
                    case ShieldType.Shield:
                        absorbedDamage = 0;
                        if (m_percent)
                        {
                            absorbedDamage = originalDamage * m_hitValue / 100;
                        }
                        else
                        {
                            absorbedDamage = originalDamage >= m_hitValue ? m_hitValue : originalDamage;
                        }

                        absorbedDamage = absorbedDamage >= m_totalHitValue ? m_totalHitValue : absorbedDamage;
                        m_totalHitValue -= absorbedDamage;

                        if (absorbedDamage > 0)
                        {
                            attackResult.ShieldType = m_shieldType;
                        }
                        attackResult.Damage = originalDamage - absorbedDamage;

                        //if (this.mpValue > 0) //TODO MP shield
                        //{
                        //    attackResult.setShieldMp((int)(absorbedDamage * this.mpValue * 0.01F));
                        //    this.effect.getEffected().getLifeStats().reduceMp((int)(absorbedDamage * this.mpValue * 0.01F));
                        //    attackResult.setReflectedSkillId(this.effect.getSkillId());
                        //}

                        if (m_totalHitValue <= 0)
                        {
                            m_effect.EndEffect();
                            return;
                        }
                        break;
                    case ShieldType.HolyProtect:
                        break;
                    case ShieldType.Protect:
                        if (GameMathHelper.IsIn3dRange(m_effect.Effector, m_effect.Effected, m_maxRadius))
                        {
                            int shieldDamage;
                            int protectorDamage;
                            if (m_percent)
                            {
                                shieldDamage = (int)(attackResult.Damage * m_totalHitValue * 0.01f);
                                protectorDamage = (int)(attackResult.Damage * m_hitValue * 0.01f);
                            }
                            else
                            {
                                shieldDamage = m_totalHitValue;
                                protectorDamage = m_hitValue;
                            }

                            attackResult.Damage = (attackResult.Damage - shieldDamage) <= 0 ? 0 : attackResult.Damage - shieldDamage;
                            attackResult.ShieldType = m_shieldType;
                            attackResult.ShieldSkillId = m_effect.SkillId;
                            attackResult.ShieldEffector = m_effect.Effector;
                            attackResult.ShieldDamage = shieldDamage;

                            m_effect.Effector.AttackController.OnAttacked(attacker, m_effect.SkillId, protectorDamage, m_effect.SkillTemplate.Type, StatAction.ProtectDamage, m_effectAction, false);
                        }
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
