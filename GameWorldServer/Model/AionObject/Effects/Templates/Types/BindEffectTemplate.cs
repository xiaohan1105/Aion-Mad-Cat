using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class BindEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        byte m_prob;//12
        public BindEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Bind, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            byte.TryParse(Reserveds[12], out m_prob);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArBind, m_elemental);
        }


        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Bind);
            effect.AbnormalState |= AbnormalState.Bind;

            if (effect.Effected.CreatureController.CastingObject is SkillObject && ((SkillObject)effect.Effected.CreatureController.CastingObject).Template.Type == SkillType.Physical)
            {
                effect.Effected.CreatureController.CancelCast();
            }
        }

        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Bind);
        }
    }
}
