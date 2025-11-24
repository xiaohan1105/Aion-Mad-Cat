using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Conditions;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class WeaponStatBoostEffectTemplate : AEffectTemplate
    {
        private int m_delta;//reserved1
        private int m_value;//reserved2
        private int m_percDelta;//reserved3
        private int m_percValue;//reserved4
        private WeaponType m_reqWeaponType;//reserved5
        private bool m_flying = false;//reserved9 flying
        private StatType m_statName;//reserved13
        public WeaponStatBoostEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.WeaponStatBoost, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            if (Enum.TryParse(Reserveds[13], true, out m_statName))
            {
                int.TryParse(Reserveds[1], out m_delta);
                int.TryParse(Reserveds[2], out m_value);
                int.TryParse(Reserveds[3], out m_percDelta);
                int.TryParse(Reserveds[4], out m_percValue);
                Enum.TryParse(Reserveds[5].Replace("_", ""), true, out m_reqWeaponType);
                m_flying = Reserveds[9] == "1";
            }
            else m_statName = StatType.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            List<AStatFunction> statFunctions = new List<AStatFunction>();
            if (m_statName != StatType.None)
            {
                AStatFunction function = null;
                if (m_value != 0 || m_delta != 0) statFunctions.Add(function = new StatAddFunction(m_statName, m_value + m_delta * effect.SkillLevel, true).WithCondition(new WeaponCondition(m_reqWeaponType)));
                if (m_percValue != 0 || m_percDelta != 0) statFunctions.Add(function = new StatPercentFunction(m_statName, m_percValue + m_percDelta * effect.SkillLevel).WithCondition(new WeaponCondition(m_reqWeaponType)));
                if (m_flying) function?.WithCondition(new FlyingCondition());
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
