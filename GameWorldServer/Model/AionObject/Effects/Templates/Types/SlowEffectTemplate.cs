using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SlowEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2
        bool m_percent;//6
        MagicalElement m_elemental;//10
        public SlowEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Slow, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            bool.TryParse(Reserveds[6], out m_percent);
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            List<AStatFunction> statFunctions = new List<AStatFunction>();
            int value = m_value + m_delta * effect.SkillLevel;

            if (m_percent)
            {
                statFunctions.Add(new StatPercentFunction(StatType.AttackDelay, -value));
            }
            else
            {
                statFunctions.Add(new StatAddFunction(StatType.AttackDelay, -value, true));
            }

            effect.SetReserved2(Order, statFunctions);

            return CalculateImmuniteEffect(effect, StatType.ArSlow, m_elemental);
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Slow);
            effect.AbnormalState |= AbnormalState.Slow;

            effect.Effected.CreatureStats.AddStat(effect, (List<AStatFunction>)effect.GetReserved2(Order));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Slow);

            effect.Effected.CreatureStats.RemoveStat(effect);
        }
    }
}
