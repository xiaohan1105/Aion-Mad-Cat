using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SkillATKDrainInstantEffectTemplate : AEffectTemplate
    {
        short m_magDelta;//1
        short m_magValue;//2
        short m_phyDelta;//3
        short m_phyValue;//4
        byte m_hpProb1;//5
        byte m_hpProb2;//6
        byte m_unk9;//9
        byte m_unk10;//10
        short m_hpPercent;//15
        short m_mpPercent;//17
        ushort _bonusDamageDelta;//20 
        ushort _bonusDamageValue;//21
        DamageRaceType[] m_bonusDamageCondition;//22 _dmg_race_type_A-D formok amik megnövelik a damaget mint pl az assa form TODO form bonus _nFlying Abnormal stat is lehet
        public SkillATKDrainInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SkillATKDrainInstant, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            short.TryParse(Reserveds[1], out m_magDelta);
            short.TryParse(Reserveds[2], out m_magValue);
            short.TryParse(Reserveds[3], out m_phyDelta);
            short.TryParse(Reserveds[4], out m_phyValue);
            byte.TryParse(Reserveds[5], out m_hpProb1);
            byte.TryParse(Reserveds[6], out m_hpProb2);
            byte.TryParse(Reserveds[9], out m_unk9);
            byte.TryParse(Reserveds[10], out m_unk10);
            short.TryParse(Reserveds[15], out m_hpPercent);
            short.TryParse(Reserveds[17], out m_mpPercent);
            ushort.TryParse(Reserveds[20], out _bonusDamageDelta);
            ushort.TryParse(Reserveds[21], out _bonusDamageValue);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            if (m_magValue != 0 || m_magDelta != 0)
            {
                int damage = m_magValue + m_magDelta * effect.SkillLevel;
                int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
                int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
                int bonusDamage = _bonusDamageValue + _bonusDamageDelta * effect.SkillLevel;
                AttackUtils.CalculateSpellResult(ref effect, damage, 0, bonusDamage, 0, accMod, CriticalProbMod2, critAddDmb, MagicalElement.None);
            }
            if (m_phyValue != 0 || m_phyDelta != 0)
            {
                int damage = m_phyValue + m_phyDelta * effect.SkillLevel;
                int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
                int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
                int bonusDamage = _bonusDamageValue + _bonusDamageDelta * effect.SkillLevel;
                AttackUtils.CalculateSkillResult(ref effect, damage, 0, bonusDamage, 0, accMod, CriticalProbMod2, critAddDmb, MagicalElement.None);
            }
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, effect.Value);
            if (m_hpPercent != 0 && Utility.ProbabilityInterval(m_hpProb1, m_hpProb2))
            {
                effect.Effector.CreatureStats.IncreaseHealthPoint(StatAction.AbsordedHp, (int)(effect.Value * m_hpPercent / 100f), effect.SkillId, EffectType);
            }
            if (m_mpPercent != 0)
            {
                effect.Effector.CreatureStats.IncreaseManaPoint(StatAction.AbsordedMp, (int)(effect.Value * m_mpPercent / 100f), effect.SkillId, EffectType);
            }
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
