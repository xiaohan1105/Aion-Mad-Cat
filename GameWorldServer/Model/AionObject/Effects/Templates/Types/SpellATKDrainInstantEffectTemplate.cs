using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SpellATKDrainInstantEffectTemplate : AEffectTemplate
    {
        short m_magDelta;//1
        short m_magValue;//2
        short m_phyDelta;//3
        short m_phyValue;//4
        ushort m_bonusDamageDelta;//8 
        ushort m_bonusDamageValue;//9                         Race => race.xml (npc templaterace type) TricoDark => race name
        DamageRaceType[] m_bonusDamageCondition;//7 _Race_TricoDark _Race_LivingWater _Race_undead _dmg_race_type_A-D formok amik megnövelik a damaget mint pl az assa form TODO form bonus _nFlying Abnormal stat is lehet
        MagicalElement m_elemental;//10
        //13 recoveryatk_ma
        short m_hpPercent;//15
        short m_mpPercent;//17
        public SpellATKDrainInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SpellATKDrainInstant, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            short.TryParse(Reserveds[1], out m_magDelta);
            short.TryParse(Reserveds[2], out m_magValue);
            short.TryParse(Reserveds[3], out m_phyDelta);
            short.TryParse(Reserveds[4], out m_phyValue);
            ushort.TryParse(Reserveds[8], out m_bonusDamageDelta);
            ushort.TryParse(Reserveds[9], out m_bonusDamageValue);
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            short.TryParse(Reserveds[15], out m_hpPercent);
            short.TryParse(Reserveds[17], out m_mpPercent);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            int phyDamage = m_phyValue + m_phyDelta * effect.SkillLevel;
            int magDamage = m_magValue + m_magDelta * effect.SkillLevel;
            int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
            int bonusDamage = m_bonusDamageValue + m_bonusDamageDelta * effect.SkillLevel;
            int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
            if (magDamage != 0)
            {
                AttackUtils.CalculateSpellResult(ref effect, magDamage, 0, bonusDamage, 0, accMod, CriticalProbMod2, critAddDmb, m_elemental);
            }
            if (phyDamage != 0)
            {
                AttackUtils.CalculateSkillResult(ref effect, phyDamage, 0, bonusDamage, 0, accMod, CriticalProbMod2, critAddDmb, MagicalElement.None);
            }
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, effect.Value);
            if (m_hpPercent != 0)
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
