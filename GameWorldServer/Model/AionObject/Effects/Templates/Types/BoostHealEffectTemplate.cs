using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Functions;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class BoostHealEffectTemplate : AEffectTemplate
    {
        private int m_delta;//reserved1
        private int m_value;//reserved2
        private bool m_percent;//reserved9
        public BoostHealEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.BoostHealEffect, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            int.TryParse(Reserveds[1], out m_delta);
            int.TryParse(Reserveds[2], out m_value);
            bool.TryParse(Reserveds[9], out m_percent);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            int valueD = m_value + (m_delta * effect.SkillLevel);
            int value = (int)(m_percent ? (effect.Effector.CreatureStats.HealSkillBoost.Value * ( 1f - (valueD / 100f))) : valueD);
            effect.SetReserved2(Order, new AStatFunction[] { new StatAddFunction(Stats.Enums.StatType.HealSkillBoost, value) });
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.AddStat(effect, (AStatFunction[])effect.GetReserved2(Order));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.RemoveStat(effect);
        }
    }
}
