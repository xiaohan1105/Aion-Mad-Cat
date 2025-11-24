using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SkillATKInstantEffectTemplate : AEffectTemplate
    {
        ushort _percDelta;//1
        ushort _perValue;//2
        ushort _delta;//3
        ushort _value;//4
        byte _prob1;//5 ?
        byte _prob2;//6 ?
        byte _randomDamageType;//8 
        ushort m_bonusDamageDelta;//9 
        ushort m_bonusDamageValue;//10.1
        MagicalElement _elemental;//10.2 ? -8 mindig a 9 negáltja vagy Elemental
        ushort _unk11;//11
        string _unk12;//12 BasicDMG NCH_SatkStunAdd_Nr
        ushort _unk13;//13 stunatk_phy stb
        EffectType m_subEffect;//14 Pulled sub effects
        bool _unk15;//15
        DamageRaceType[] m_bonusDamageCondition;//16 _dmg_race_type_A-D formok amik megnövelik a damaget mint pl az assa form TODO form bonus _nFlying Abnormal stat is lehet
        byte _prob17;//17 ?
        byte m_subEffectChance;//18
        public SkillATKInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SkillATKInstant, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out _percDelta);
            ushort.TryParse(Reserveds[2], out _perValue);
            ushort.TryParse(Reserveds[3], out _delta);
            ushort.TryParse(Reserveds[4], out _value);

            byte.TryParse(Reserveds[5], out _prob1);
            if (!byte.TryParse(Reserveds[6], out _prob2)) _prob2 = 100;

            byte.TryParse(Reserveds[8], out _randomDamageType);
            ushort.TryParse(Reserveds[9], out m_bonusDamageDelta);
            ushort.TryParse(Reserveds[10], out m_bonusDamageValue);

            if (Reserveds[10] == null || !Enum.TryParse(Reserveds[10], true, out _elemental)) _elemental = MagicalElement.None;
            if (Reserveds[14] == null || !Enum.TryParse(Reserveds[14], true, out m_subEffect)) m_subEffect = EffectType.None;

            if (Reserveds[22] != null)
            {
                string[] splitter = Reserveds[22].Trim().Split(' ');
                m_bonusDamageCondition = new DamageRaceType[splitter.Length];
                for (int i = 0; i < splitter.Length; i++)
                {
                    if (!Enum.TryParse(splitter[i].Replace("_", ""), true, out m_bonusDamageCondition[i])) m_bonusDamageCondition[i] = DamageRaceType.None;
                }
            }

            byte.TryParse(Reserveds[17], out _prob17);
            if (!byte.TryParse(Reserveds[18], out m_subEffectChance)) m_subEffectChance = 100;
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
            if (m_subEffect != EffectType.None && (m_subEffectChance == 0 || Utility.ProbabilityInterval(_prob17, m_subEffectChance)))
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
