using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using System;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Effects.Templates
{
    public abstract class AEffectTemplate
    {
        public SkillTemplate SkillTemplate { get; private set; }
        public byte Order { get; set; }
        public EffectType EffectType { get; protected set; }//_type
        public bool NoResist { get; set; } = false;//_noresist
        public int Remain1 { get; set; }//_remain1
        public int Remain2 { get; set; }//_remain2
        public int RandomTime { get; set; }//randomtime ha nem 0 akkor RemainTime és közte lévő random érték adja a valós remaintime-ot
        public int EffectId { get; set; } = 0;//_d 
        public string[] Reserveds { get; set; } = new string[36];//_reserveds
        public string ReservedCond1 { get; set; }
        public short ReservedCond1Prob1 { get; set; }
        public short ReservedCond1Prob2 { get; set; }
        public string ReservedCond2 { get; set; }
        public short ReservedCond2Prob1 { get; set; }
        public short ReservedCond2Prob2 { get; set; }
        public SkillEffectTargetType TargetType { get; set; }//_target_type
        public int ActiveLevel { get; set; }//_active_level
        public int AccMod1 { get; set; }//_acc_mod1
        public int AccMod2 { get; set; }//_acc_mod2
        public int CriticalProbMod1 { get; set; }//_critical_prob_mod1
        public int CriticalProbMod2 { get; set; }//_critical_prob_mod2
        public int CriticalAddDmgProbMod1 { get; set; }//_critical_add_dmb_prob_mod1
        public int CriticalAddDmgProbMod2 { get; set; }//_critical_add_dmb_prob_mod2
        public int BasicLv { get; set; }//_BasicLv
        public int CheckTime { get; set; }//_CheckTime
        public int CheckForChain { get; set; }//_CheckForChain
        public int CondAttackDir { get; set; }//_cond_attack_dir
        public int CondAttackDirProb1 { get; set; }//_cond_attack_dir_prob1
        public int CondAttackDirProb2 { get; set; }//_cond_attack_dir_prob2
        public int[] CondPreEffect { get; set; }//_cond_pre
        public int CondPreEffectProb1 { get; set; }//_cond_preprob1
        public int CondPreEffectProb2 { get; set; }//_cond_preprob2
        public Race[] CondRace { get; set; }//_cond_race
        public int CondRaceProb1 { get; set; }//_cond_race_prob1
        public int CondRaceProb2 { get; set; }//_cond_race_prob2
        public AbnormalState CondStatus { get; set; } = AbnormalState.None;//_cond_status
        public int CondStatusProb1 { get; set; }//_cond_status_prob1
        public int CondStatusProb2 { get; set; }//_cond_status_prob2
        public int HopA { get; set; }//_hop_a
        public int HopB { get; set; }//_hop_b
        public SkillEffectHopType HopType { get; set; }//_hop_type

        protected AEffectTemplate(EffectType effectType, SkillTemplate skillTemplate)
        {
            EffectType = effectType;
            SkillTemplate = skillTemplate;
        }

        public virtual void InitializeEffectTemplate()
        {
            Reserveds = null;
        }
        /// <summary>
        /// Ellenőrzi, hogy az előfeltételek teljesülnek-e az effect sikerességéhez.
        /// A method a <see cref="CalculateEffect"/> elött futt le és ha nem sikeres nem megy tovább
        /// </summary>
        /// <param name="effect"></param>
        /// <returns></returns>
        public bool Useable(SkillEffect effect)
        {
            if (CondPreEffect != null && CondPreEffect.Length > 0)
            {
                if (CondPreEffectProb2 == 0 || Utility.ProbabilityInterval(CondPreEffectProb1, CondPreEffectProb2))
                {
                    foreach (byte orientId in CondPreEffect)
                    {
                        if (!effect.SuccessEffects.Select(e => e.Order).Contains(orientId) && CondPreEffectProb2 != 0 && !Utility.ProbabilityInterval(CondPreEffectProb1, CondPreEffectProb2)) return false;
                    }
                }
            }
            if (CondRace != null && CondRace.Length > 0)
            {
                if (CondRaceProb2 == 0 || Utility.ProbabilityInterval(CondRaceProb1, CondRaceProb2))
                {
                    foreach (var race in CondRace)
                    {
                        if (race == effect.Effected.Race) goto Continue1;
                    }
                    return false;
                }
            }
            Continue1:

            if (CondStatus != AbnormalState.None)
            {
                if (CondStatusProb2 == 0 || Utility.ProbabilityInterval(CondStatusProb1, CondStatusProb2))
                {
                    if (CondStatus.HasFlag(effect.Effected.EffectController.AbnormalStatus & CondStatus))
                        return false;
                }
            }
            //TODO Attack Dir
            return true;
        }
        /// <summary>
        /// Az effect indulása elött kiszámolja, hogy milyen értékek válhatóak majd damage, heal értékek
        /// Ezekbe beleszámolja az esetleges csökentéseket valamint védelmeket
        /// </summary>
        /// <param name="effect"></param>
        /// <returns></returns>
        public bool Calculate(SkillEffect effect)
        {
            if (effect.IsPassive)
            {
                effect.SuccessEffects.Add(this);
                return true;
            }

            if (!Useable(effect)) return false;

            if (!CalculateEffect(effect))
            {
                effect.AttackStatus = AttackStatus.Buff;
                return false;
            }

            if (!NoResist)
            {
                int resistBoost = effect.Effected.EffectController.GetResistBoost(effect.SkillTemplate.SubType);

                int accMod = AccMod2 + AccMod1 * effect.SkillLevel + resistBoost;
                switch (effect.SkillTemplate.Type)
                {
                    case SkillType.Physical:
                        if (AttackCalculator.CalculatePhysicalDodgeRate(effect.Effector, effect.Effected, accMod)) return false;
                        break;
                    case SkillType.Magical:
                        if (AttackCalculator.CalculateMagicalResistRate(effect.Effector, effect.Effected, accMod)) return false;
                        break;
                }
            }

            switch (HopType)
            {
                case SkillEffectHopType.Damage:
                    effect.HateValue = effect.Value;
                    break;
                case SkillEffectHopType.SkillLv:
                    effect.HateValue = HopB + HopA * effect.SkillLevel;
                    break;
                default:
                    effect.HateValue = 1;
                    break;
            }

            effect.HateValue += effect.Effector.CreatureStats.GetStat(StatType.BoostHate, effect.HateValue).Value;
            effect.SuccessEffects.Add(this);

            return true;
        }
        public abstract bool CalculateEffect(SkillEffect effect);
        public virtual void ApplyEffect(SkillEffect effect)
        {
            effect.AddToEffectedContoller();
        }
        public abstract void StartEffect(SkillEffect effect);
        public abstract void EndEffect(SkillEffect effect);

        protected static bool CalculateImmuniteEffect(SkillEffect effect, StatType arStat = StatType.None, MagicalElement magicalElement = MagicalElement.None)
        {
            if (!arStat.IsArStat()) return true;

            int effectPower = 1000 + effect.Effector.CreatureStats.GetStat(arStat).Value;

            if (magicalElement != MagicalElement.None)
                effectPower -= effect.Effected.CreatureStats.GetStat(magicalElement.GetResistStat()).Value;

            effectPower -= effect.Effected.CreatureStats.GetStat(StatType.AllArp).Value;
            effectPower -= effect.Effected.CreatureStats.GetStat(arStat.GetAprStat()).Value;

            return Utility.Random.Next(1000) <= effectPower;
        }
    }
}
