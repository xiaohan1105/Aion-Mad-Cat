using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using System;
using System.Collections.Generic;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.Stats.Functions;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Conditions;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ShieldMasteryEffectTemplate : AEffectTemplate
    {
        ushort m_percentDelta;//1
        ushort m_percentValue;//2
        ushort m_delta;//3
        ushort m_value;//4

        public ShieldMasteryEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.ShieldMastery, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_percentDelta);
            ushort.TryParse(Reserveds[2], out m_percentValue);
            ushort.TryParse(Reserveds[3], out m_delta);
            ushort.TryParse(Reserveds[4], out m_value);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            List<AStatFunction> statFunctions = new List<AStatFunction>();

            int value = m_percentValue + m_percentDelta * effect.SkillLevel;
            if (value != 0)
            {
                statFunctions.Add(new StatPercentFunction(StatType.Block, value).WithCondition(new ShieldCondition()));
            }
            value = m_value + m_delta * effect.SkillLevel;
            if (value != 0)
            {
                statFunctions.Add(new StatAddFunction(StatType.Block, value).WithCondition(new ShieldCondition()));
            }
            effect.SetReserved2(Order, statFunctions);
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.AddStat(effect, (List<AStatFunction>)effect.GetReserved2(Order));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.RemoveStat(effect);
        }
    }
}
