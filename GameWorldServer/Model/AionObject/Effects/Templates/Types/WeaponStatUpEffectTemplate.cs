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
    class WeaponStatUpEffectTemplate : AEffectTemplate
    {
        private int m_delta1;//reserved1
        private int m_value1;//reserved2
        private int m_delta2;//reserved3
        private int m_value2;//reserved4
        private WeaponType m_type;//reserved5
        private int m_delta3;//reserved15
        private int m_value3;//reserved16
        private int m_delta4;//reserved19
        private int m_value4;//reserved20
        private StatType m_statName1;//reserved13
        private StatType m_statName2;//reserved14
        private StatType m_statName3;//reserved18
        private StatType m_statName4;//reserved22
        private bool m_isPercent1;//reserved6
        private bool m_isPercent2;//reserved7
        private bool m_isPercent3;//reserved17
        private bool m_isPercent4;//reserved21
        public WeaponStatUpEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.WeaponStatUp, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            if (!Enum.TryParse(Reserveds[5], true, out m_type)) m_type = WeaponType.NoWeapon;

            if (Enum.TryParse(Reserveds[13], true, out m_statName1))
            {
                int.TryParse(Reserveds[2], out m_value1);
                int.TryParse(Reserveds[1], out m_delta1);
                if (Reserveds[6] == "1") m_isPercent1 = true;
            }
            else m_statName1 = StatType.None;
            if (Enum.TryParse(Reserveds[14], true, out m_statName2))
            {
                int.TryParse(Reserveds[4], out m_value2);
                int.TryParse(Reserveds[3], out m_delta2);
                if (Reserveds[7] == "1") m_isPercent2 = true;
            }
            else m_statName2 = StatType.None;
            if (Enum.TryParse(Reserveds[18], true, out m_statName3))
            {
                int.TryParse(Reserveds[16], out m_value3);
                int.TryParse(Reserveds[15], out m_delta3);
                if (Reserveds[17] == "1") m_isPercent3 = true;
            }
            else m_statName3 = StatType.None;
            if (Enum.TryParse(Reserveds[22], true, out m_statName4))
            {
                int.TryParse(Reserveds[20], out m_value4);
                int.TryParse(Reserveds[19], out m_delta4);
                if (Reserveds[21] == "1") m_isPercent4 = true;
            }
            else m_statName4 = StatType.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            List<AStatFunction> statFunctions = new List<AStatFunction>();
            int value;
            if (m_statName1 != StatType.None)
            {
                value = m_value1 + m_delta1 * effect.SkillLevel;
                if (m_isPercent1) statFunctions.Add(new StatPercentFunction(m_statName1, value).WithCondition(new WeaponCondition(m_type)));
                else statFunctions.Add(new StatAddFunction(m_statName1, value, true).WithCondition(new WeaponCondition(m_type)));
            }
            if (m_statName2 != StatType.None)
            {
                value = m_value2 + m_delta2 * effect.SkillLevel;
                if (m_isPercent2) statFunctions.Add(new StatPercentFunction(m_statName2, value).WithCondition(new WeaponCondition(m_type)));
                else statFunctions.Add(new StatAddFunction(m_statName2, value, true).WithCondition(new WeaponCondition(m_type)));
            }
            if (m_statName3 != StatType.None)
            {
                value = m_value3 + m_delta3 * effect.SkillLevel;
                if (m_isPercent3) statFunctions.Add(new StatPercentFunction(m_statName3, value).WithCondition(new WeaponCondition(m_type)));
                else statFunctions.Add(new StatAddFunction(m_statName3, value, true).WithCondition(new WeaponCondition(m_type)));
            }
            if (m_statName4 != StatType.None)
            {
                value = m_value4 + m_delta4 * effect.SkillLevel;
                if (m_isPercent4) statFunctions.Add(new StatPercentFunction(m_statName4, value).WithCondition(new WeaponCondition(m_type)));
                else statFunctions.Add(new StatAddFunction(m_statName4, value, true).WithCondition(new WeaponCondition(m_type)));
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
