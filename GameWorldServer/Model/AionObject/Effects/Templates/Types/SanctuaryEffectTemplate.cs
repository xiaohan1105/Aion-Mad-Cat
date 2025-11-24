using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SanctuaryEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        public SanctuaryEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Sanctuary, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Sanctuary = true;
            base.ApplyEffect(effect);
        }
        public override void StartEffect(SkillEffect effect)
        {
 
        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
