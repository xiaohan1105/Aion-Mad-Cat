using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class CaseHealEffectTemplate : AEffectTemplate
    {
        private ushort m_delta;//reserved1
        private ushort m_value;//reserved2
        private bool m_percent;//reserved6
        private bool m_unk7;//reserved7
        private bool m_unk8;//reserved8
        private byte m_unk9;//reserved9
        private byte m_belowValue;//reserved10
        private HealType m_healType;//reserved13
        public CaseHealEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.CaseHeal, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            if (Reserveds[6] == "1") m_percent = true;
            bool.TryParse(Reserveds[7], out m_unk7);
            bool.TryParse(Reserveds[8], out m_unk8);
            byte.TryParse(Reserveds[9], out m_unk9);
            byte.TryParse(Reserveds[10], out m_belowValue);
            Enum.TryParse(Reserveds[13], true, out m_healType);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.AttackStatus = AttackStatus.NormalHit;
            int resultValue = m_value + m_delta * effect.SkillLevel;
            int maxValue = 0;
            int boostHealAdd = 0;
            int boostHeal = 0;
            switch (m_healType)
            {
                case HealType.HP:
                    maxValue = effect.Effected.CreatureStats.MaxHealthPoint.Value;
                    boostHealAdd = effect.Effector.CreatureStats.HealSkillBoost.Value;
                    boostHeal = effect.Effector.CreatureStats.GetStat(StatType.HealSkillBoost, resultValue).Value;
                    break;
                case HealType.MP:
                    maxValue = effect.Effected.CreatureStats.MaxManaPoint.Value;
                    boostHealAdd = effect.Effector.CreatureStats.GetStat(StatType.MpHealSkillBoost).Value;
                    boostHeal = effect.Effector.CreatureStats.GetStat(StatType.MpHealSkillBoost, resultValue).Value;
                    break;
                case HealType.DP://TODO Dp
                    break;
                case HealType.FP://TODO Fp
                    break;
            }
            if (m_percent)
                resultValue = (int)(maxValue * resultValue / 100f);

            if (boostHealAdd > 0)
            {
                resultValue = (int)(boostHeal + boostHeal * boostHealAdd / 1000f);
            }
            switch (m_healType)
            {
                case HealType.HP:
                    effect.Value = effect.Effector.CreatureStats.GetStat(StatType.HealSkillBoost, resultValue).Value;
                    return effect.Effected.CreatureStats.HealthPercent < m_belowValue;
                case HealType.MP:
                    effect.Value = effect.Effector.CreatureStats.GetStat(StatType.MpHealSkillBoost, resultValue).Value;
                    return effect.Effected.CreatureStats.ManaPercent < m_belowValue;
                case HealType.DP://TODO
                    break;
                case HealType.FP://TODO
                    break;
            }
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            switch (m_healType)
            {
                case HealType.HP:
                    effect.Effected.CreatureStats.IncreaseHealthPoint(StatAction.NaturalHp, effect.Value, effect.SkillId, EffectType);
                    break;
                case HealType.MP:
                    effect.Effected.CreatureStats.IncreaseManaPoint(StatAction.HealMp, effect.Value, effect.SkillId, EffectType);
                    break;
                case HealType.DP:
                    break;
                case HealType.FP:
                    if (effect.Effected is PlayerObject player)
                        player.PlayerStats.IncreaseFlyPoint(StatAction.HealFp, effect.Value, effect.SkillId, EffectType);
                    break;
            }
        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
