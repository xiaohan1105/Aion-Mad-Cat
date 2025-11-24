using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Functions;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class BoostSkillCastingTimeEffectTemplate : AEffectTemplate
    {
        private int m_delta;//reserved1
        private int m_value;//reserved2
        private SkillSubType m_skillSubType;//reserved3
        public BoostSkillCastingTimeEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.BoostSkillCastingTime, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            if (Enum.TryParse(Reserveds[3], true, out m_skillSubType))
            {
                int.TryParse(Reserveds[1], out m_delta);
                int.TryParse(Reserveds[2], out m_value);
            }
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            List<AStatFunction> statFunctions = new List<AStatFunction>();
            int value = m_value + m_delta * effect.SkillLevel;
            statFunctions.Add(new StatAddFunction(m_skillSubType.GetCastingBoostStatType(), value, true));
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
