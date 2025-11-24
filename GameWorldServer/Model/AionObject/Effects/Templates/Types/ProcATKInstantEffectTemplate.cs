using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ProcATKInstantEffectTemplate : AEffectTemplate
    {
        ushort _delta;//1
        ushort _value;//2
        ushort _percDelta;//3
        ushort _perValue;//4
        byte _prob1;//5 ?
        byte _prob2;//6 ?
        byte _randomDamageType;//8 
        ushort m_bonusDamageDelta;//9 
        ushort m_bonusDamageValue;//10.1
        MagicalElement _elemental;//10.2 ? -8 mindig a 9 negáltja vagy Elemental
        ushort _unk11;//11
        ushort _unk12;//12
        EffectType m_subEffect;//14 Pulled sub effects
        bool _unk15;//15
        string _unk16;//16 race
        byte _prob17;//17 ?
        byte m_subeffectChance;//18 ?
        public ProcATKInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.ProcATKInstant, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out _delta);
            ushort.TryParse(Reserveds[2], out _value);
            ushort.TryParse(Reserveds[3], out _percDelta);
            ushort.TryParse(Reserveds[4], out _perValue);

            byte.TryParse(Reserveds[5], out _prob1);
            if (!byte.TryParse(Reserveds[6], out _prob2)) _prob2 = 100;

            byte.TryParse(Reserveds[8], out _randomDamageType);
            ushort.TryParse(Reserveds[9], out m_bonusDamageDelta);
            ushort.TryParse(Reserveds[10], out m_bonusDamageValue);

            if (Reserveds[10] == null || !Enum.TryParse(Reserveds[10], true, out _elemental)) _elemental = MagicalElement.None;
            if (Reserveds[14] == null || !Enum.TryParse(Reserveds[14], true, out m_subEffect)) m_subEffect = EffectType.None;

            byte.TryParse(Reserveds[17], out _prob17);
            if (!byte.TryParse(Reserveds[18], out m_subeffectChance)) m_subeffectChance = 100;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            if (_prob2 == 0 || Utility.ProbabilityInterval(_prob1, _prob2))
            {
                int damage = _value + _delta * effect.SkillLevel;
                int percDamage = _perValue + _percDelta * effect.SkillLevel;
                int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
                int bonusDamage = m_bonusDamageValue + m_bonusDamageDelta * effect.SkillLevel;
                int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
                AttackUtils.CalculateSkillResult(ref effect, damage, percDamage, bonusDamage, _randomDamageType, accMod, CriticalProbMod2, critAddDmb, _elemental);
            }
            if (m_subEffect != EffectType.None && (m_subeffectChance == 0 || Utility.ProbabilityInterval(_prob17, m_subeffectChance)))
            {
                effect.SubEffect = EffectFactory.CreateEffect(m_subEffect.GetDefaultSkill(), effect.Effector, effect.Effected, effect.OwnerSkill)?.Initialize();//TODO default skills
            }
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, effect.Value, effect.SkillTemplate.Type);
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
