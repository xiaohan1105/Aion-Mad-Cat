using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Factories;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class CarveSignetEffectTemplate : AEffectTemplate
    {
        ushort _percDelta;//1
        ushort _perValue;//2
        ushort _delta;//3
        ushort _value;//4
        EffectType m_subEffect;//7 sub effect
        byte m_signetLvlBonus;//10 signetlvlbonus
        ushort _unk11;//11
        byte m_signet;//13 signet 5 => SYSTEM_SKILL_SIGNET5
        byte m_signetLvl;//14 signetlvl
        byte m_prob15;//15
        byte m_prob16;//16
        byte _prob17;//17 ?
        byte _prob18;//18 ?
        ushort m_bonusDamageDelta;//20 
        ushort m_bonusDamageValue;//21
        DamageRaceType[] m_bonusDamageCondition;//22 _dmg_race_type_A-D formok amik megnövelik a damaget mint pl az assa form TODO form bonus _nFlying Abnormal stat is lehet
        public CarveSignetEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.CarveSignet, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out _delta);
            ushort.TryParse(Reserveds[2], out _value);
            ushort.TryParse(Reserveds[3], out _percDelta);
            ushort.TryParse(Reserveds[4], out _perValue);

            if (Reserveds[7] == null || !Enum.TryParse(Reserveds[7], true, out m_subEffect)) m_subEffect = EffectType.None;

            byte.TryParse(Reserveds[10], out m_signetLvlBonus);
            byte.TryParse(Reserveds[13], out m_signet);
            byte.TryParse(Reserveds[14], out m_signetLvl);

            byte.TryParse(Reserveds[15], out m_prob15);
            if (!byte.TryParse(Reserveds[16], out m_prob16)) m_prob16 = 100;

            byte.TryParse(Reserveds[17], out _prob17);
            if (!byte.TryParse(Reserveds[18], out _prob18)) _prob18 = 100;

            ushort.TryParse(Reserveds[20], out m_bonusDamageDelta);
            ushort.TryParse(Reserveds[21], out m_bonusDamageValue);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            int damage = _value + _delta * effect.SkillLevel;
            int percDamage = _perValue + _percDelta * effect.SkillLevel;
            int bonusDamage = m_bonusDamageValue + m_bonusDamageDelta * effect.SkillLevel;
            int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
            int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
            AttackUtils.CalculateSkillResult(ref effect, damage, percDamage, bonusDamage, 0, accMod, CriticalProbMod2, critAddDmb, MagicalElement.None);

            if (m_prob16 == 0 || Utility.ProbabilityInterval(m_prob15, m_prob16))
            {
                effect.Signet = m_signet;
                effect.SignetLevel = m_signetLvl;
                EffectFactory.CreateEffect($"signet{m_signet}_{m_signetLvl}", effect.Effector, effect.Effected, effect.OwnerSkill, (ushort)(m_signetLvlBonus + 1))?.Initialize()?.ApplyEffect(); 
            }
            if (m_subEffect != EffectType.None && (_prob18 == 0 || Utility.ProbabilityInterval(_prob17, _prob18)))
            {
                effect.SubEffect = EffectFactory.CreateEffect(m_subEffect.GetDefaultSkill(), effect.Effector, effect.Effected, effect.OwnerSkill)?.Initialize();//TODO default skills
            }

            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, effect.Value);
            effect.SubEffect?.ApplyEffect();
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
