using System;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class OpenAerialEffectTemplate : AEffectTemplate
    {

        MagicalElement m_elemental;//10
        public OpenAerialEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.OpenAerial, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArOpenAreial, m_elemental);
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            if (!effect.Effected.EffectController.HasPhysicalState && !effect.Effected.EffectController.IsAbnormalState(AbnormalState.Stumble))
            {
                effect.AddToEffectedContoller();
            }
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.OpenAerial);
            effect.AbnormalState |= AbnormalState.OpenAerial;
            effect.EffectMoveType = EffectMoveType.OpenAerial;

            effect.Effected.EffectController.RemoveType(EffectType.Paralyze, true);

            effect.Effected.CreatureController.CancelCast();

            effect.Effected.MoveController.StopMove();
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.OpenAerial);
        }
    }
}
