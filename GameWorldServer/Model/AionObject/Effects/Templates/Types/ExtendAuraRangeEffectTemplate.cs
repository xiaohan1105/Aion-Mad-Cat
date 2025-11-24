using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ExtendAuraRangeEffectTemplate : AEffectTemplate
    {
        short m_value;//2
        public ExtendAuraRangeEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.ExtendAuraRange, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            short.TryParse(Reserveds[2], out m_value);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.ExtendAuraRange = m_value;
        }

        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.ExtendAuraRange -= m_value;
        }
    }
}
