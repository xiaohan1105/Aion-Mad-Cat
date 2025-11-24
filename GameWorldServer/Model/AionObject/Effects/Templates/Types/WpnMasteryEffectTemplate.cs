using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using System;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.Stats.Functions;
using System.Collections.Generic;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Conditions;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class WpnMasteryEffectTemplate : AEffectTemplate
    {
        ushort m_percentDelta;//1
        ushort m_percentValue;//2
        ushort m_delta;//3
        ushort m_value;//4
        WeaponType m_type;//5

        public WpnMasteryEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.WpnMastery, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_percentDelta);
            ushort.TryParse(Reserveds[2], out m_percentValue);
            ushort.TryParse(Reserveds[3], out m_delta);
            ushort.TryParse(Reserveds[4], out m_value);

            if (Enum.TryParse(Reserveds[5], true, out m_type)) m_type = WeaponType.NoWeapon;

        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            List<AStatFunction> statFunctions = new List<AStatFunction>();
            StatType statType;

            if (m_type.IsMagical()) statType = StatType.MagicalAttack;
            else statType = StatType.PhyAttack;

            int value = m_percentValue + m_percentDelta * effect.SkillLevel;
            if (value != 0)
            {
                statFunctions.Add(new StatPercentFunction(statType, value).WithCondition(new WeaponCondition(m_type)));
            }
            value = m_value + m_delta * effect.SkillLevel;
            if (value != 0)
            {
                statFunctions.Add(new StatAddFunction(statType, value).WithCondition(new WeaponCondition(m_type)));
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
