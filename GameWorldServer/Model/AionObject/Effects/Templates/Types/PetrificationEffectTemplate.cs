using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class PetrificationEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        public PetrificationEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Petrification, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArPerification, m_elemental);
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.MoveController.StopMove();
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Petrification);
            effect.AbnormalState |= AbnormalState.Petrification;
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Petrification);
        }
    }
}
