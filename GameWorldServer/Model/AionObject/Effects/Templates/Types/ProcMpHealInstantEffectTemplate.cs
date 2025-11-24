using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ProcMpHealInstantEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2
        bool m_percent;//6
        MagicalElement m_element;//10
        ushort m_unk;//11

        public ProcMpHealInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.ProcMpHealInstant, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            bool.TryParse(Reserveds[6], out m_percent);
            Enum.TryParse(Reserveds[10], out m_element);
            ushort.TryParse(Reserveds[11], out m_unk);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.AttackStatus = AttackStatus.NormalHit;
            int resultValue = m_value + m_delta * effect.SkillLevel;
            int maxMp = effect.Effected.CreatureStats.MaxManaPoint.Value;
            if (m_percent)
                resultValue = (int)(maxMp * resultValue / 100f);

            int boostHealAdd = effect.Effector.CreatureStats.HealSkillBoost.Value;
            int boostHeal = effect.Effector.CreatureStats.GetStat(StatType.MpHealSkillBoost, resultValue).Value;
            if (boostHealAdd > 0)
            {
                resultValue = (int)(boostHeal + boostHeal * boostHealAdd / 1000f);
            }
            effect.Value = -effect.Effector.CreatureStats.GetStat(StatType.MpHealSkillBoost, resultValue).Value;
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.IncreaseManaPoint(StatAction.HealMp, -effect.Value, effect.SkillId, EffectType);
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
