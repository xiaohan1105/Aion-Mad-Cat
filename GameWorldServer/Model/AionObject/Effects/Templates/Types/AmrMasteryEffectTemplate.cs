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
    class AmrMasteryEffectTemplate : AEffectTemplate
    {
        ushort m_phyPercentDelta;//1
        ushort m_phyPercentValue;//2
        ushort m_phyDelta;//3
        ushort m_phyValue;//4
        ArmorType m_type;//5
        ushort m_magPercentDelta;//6
        ushort m_magPercentValue;//7
        ushort m_magDelta;//8
        ushort m_magValue;//9

        public AmrMasteryEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.AmrMastery, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_phyPercentDelta);
            ushort.TryParse(Reserveds[2], out m_phyPercentValue);
            ushort.TryParse(Reserveds[3], out m_phyDelta);
            ushort.TryParse(Reserveds[4], out m_phyValue);

            if (Enum.TryParse(Reserveds[5], true, out m_type)) m_type = ArmorType.NoArmor;

            ushort.TryParse(Reserveds[6], out m_magPercentDelta);
            ushort.TryParse(Reserveds[7], out m_magPercentValue);
            ushort.TryParse(Reserveds[8], out m_magDelta);
            ushort.TryParse(Reserveds[9], out m_magValue);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            List<AStatFunction> statFunctions = new List<AStatFunction>();

            int value = m_phyPercentValue + m_phyPercentDelta * effect.SkillLevel;
            if (value != 0)
            {
                statFunctions.Add(new StatPercentFunction(StatType.PhysicalDefend, value).WithCondition(new ArmorCondition(m_type)));
            }
            value = m_phyValue + m_phyDelta * effect.SkillLevel;
            if (value != 0)
            {
                statFunctions.Add(new StatAddFunction(StatType.PhysicalDefend, value).WithCondition(new ArmorCondition(m_type)));
            }
            value = m_magPercentValue + m_magPercentDelta * effect.SkillLevel;
            if (value != 0)
            {
                statFunctions.Add(new StatPercentFunction(StatType.MagicalDefend, value).WithCondition(new ArmorCondition(m_type)));
            }
            value = m_magValue + m_magDelta * effect.SkillLevel;
            if (value != 0)
            {
                statFunctions.Add(new StatAddFunction(StatType.MagicalDefend, value).WithCondition(new ArmorCondition(m_type)));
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
