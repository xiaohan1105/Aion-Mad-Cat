using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class HealInstantEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2
        bool m_percent;//6
        MagicalElement m_element;//10
        public HealInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.HealInstant, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            if (Reserveds[6] == "1") m_percent = true;
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            Enum.TryParse(Reserveds[10], out m_element);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.AttackStatus = AttackStatus.NormalHit;
            int resultValue = m_value + m_delta * effect.SkillLevel;
            int maxHp = effect.Effected.CreatureStats.MaxHealthPoint.Value;
            if (m_percent)
                resultValue = (int)(maxHp * resultValue / 100f);

            int boostHealAdd = effect.Effector.CreatureStats.HealSkillBoost.Value;
            int boostHeal = effect.Effector.CreatureStats.GetStat(StatType.HealSkillBoost, resultValue).Value;
            if (boostHealAdd > 0)
            {
                resultValue = (int)(boostHeal + boostHeal * boostHealAdd / 1000f);
            }
            effect.Value = -effect.Effector.CreatureStats.GetStat(StatType.HealSkillBoost, resultValue).Value;
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.IncreaseHealthPoint(StatAction.NaturalHp, -effect.Value, effect.SkillId, EffectType);
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
