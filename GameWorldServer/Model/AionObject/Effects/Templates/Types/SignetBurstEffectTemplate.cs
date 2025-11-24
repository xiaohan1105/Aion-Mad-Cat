using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SignetBurstEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2
        byte _prob1;//5 ?
        byte _prob2;//6 ?
        byte m_signet;//7
        byte m_signetLvl;//8
        MagicalElement m_elemental;//10
        EffectType m_subEffect;//15 Pulled sub effects
        bool m_addEffect;//16
        byte _prob17;//17
        byte m_subEffectProb;//18
        ushort m_bonusDamageDelta;//20
        ushort m_bonusDamageValue;//21
        DamageRaceType[] m_bonusDamageCondition;//22 _dmg_race_type_A-D formok amik megnövelik a damaget mint pl az assa form TODO form bonus _nFlying Abnormal stat is lehet

        public SignetBurstEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SignetBurst, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            byte.TryParse(Reserveds[5], out _prob1);
            if (!byte.TryParse(Reserveds[6], out _prob2)) _prob2 = 100;
            byte.TryParse(Reserveds[7], out m_signet);
            byte.TryParse(Reserveds[8], out m_signetLvl);

            if (Reserveds[10] == null || !Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
            if (Reserveds[15] == null || !Enum.TryParse(Reserveds[15], true, out m_subEffect)) m_subEffect = EffectType.None;

            bool.TryParse(Reserveds[16], out m_addEffect);
            byte.TryParse(Reserveds[17], out _prob17);
            byte.TryParse(Reserveds[18], out m_subEffectProb);

            ushort.TryParse(Reserveds[20], out m_bonusDamageDelta);
            ushort.TryParse(Reserveds[21], out m_bonusDamageValue);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            SkillEffect signetEffect = effect.Effected.EffectController.GetEffect($"signet{m_signetLvl}_{m_signet}");//TODO Test
            if (_prob2 == 0 || Utility.ProbabilityInterval(_prob1, _prob2))
            {
                float damage = m_value + m_delta * effect.SkillLevel;
                int bonusDamage = m_bonusDamageValue + m_bonusDamageDelta * effect.SkillLevel;
                int accMod = AccMod2 + AccMod1 * effect.SkillLevel;

                if (signetEffect != null)
                {
                    switch (signetEffect.SkillLevel)//TODO change lvl
                    {
                        case 1:
                            damage *= 0.2f;
                            break;
                        case 2:
                            damage *= 0.5f;
                            break;
                        case 3:
                            damage *= 1.0f;
                            break;
                        case 4:
                            damage *= 1.2f;
                            break;
                        case 5:
                            damage *= 1.5f;
                            break;
                    }
                    int mAccurancy = effect.Effector.CreatureStats.MagicalAccuracy.Value;
                    switch (signetEffect.SkillLevel)//TODO change lvl
                    {
                        case 1:
                            accMod = (int)(-10.8f * mAccurancy);
                            break;
                        case 2:
                            accMod = (int)(-10.5f * mAccurancy);
                            break;
                        case 3:
                            accMod = 0;
                            break;
                        case 4:
                            accMod = (int)(13.5f * mAccurancy);
                            break;
                        case 5:
                            accMod = (int)(18.5f * mAccurancy);
                            break;
                    }
                }


                int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
                AttackUtils.CalculateSpellResult(ref effect, (int)damage, 0, bonusDamage, 0, accMod, CriticalProbMod2, critAddDmb, m_elemental);
            }
            signetEffect?.EndEffect();
            if (m_subEffect != EffectType.None && (m_subEffectProb == 0 || Utility.ProbabilityInterval(_prob17, m_subEffectProb)))
            {
                effect.SubEffect = EffectFactory.CreateEffect(m_subEffect.GetDefaultSkill(), effect.Effector, effect.Effected, effect.OwnerSkill, (ushort)(m_addEffect ? signetEffect?.SkillLevel ?? 1 : 1))?.Initialize();//TODO default skills
            }
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
