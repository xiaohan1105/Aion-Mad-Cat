using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SilenceEffectTemplate : AEffectTemplate
    {

        MagicalElement m_elemental;//10
        public SilenceEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Silence, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArSilence, m_elemental);
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Silence);
            effect.AbnormalState |= AbnormalState.Silence;
            if (effect.Effected.CreatureController.CastingObject is SkillObject && ((SkillObject)effect.Effected.CreatureController.CastingObject).Template.Type == SkillType.Magical)
            {
                effect.Effected.CreatureController.CancelCast();
            }
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Silence);
        }
    }
}
