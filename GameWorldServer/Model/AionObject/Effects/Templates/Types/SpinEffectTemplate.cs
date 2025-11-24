using System;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SpinEffectTemplate : AEffectTemplate
    {

        MagicalElement m_elemental;//10
        public SpinEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Spin, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArSpin, m_elemental);
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Spin);
            effect.AbnormalState |= AbnormalState.Spin;
            effect.SkillEffectStatus = SkillEffectStatus.Spin;

            effect.Effected.EffectController.RemoveType(EffectType.Paralyze, true);

            effect.Effected.CreatureController.CancelCast();

            effect.Effected.MoveController.StopMove();

            effect.Effected.WorldPosition.Heading = effect.Effector.WorldPosition.Heading;//back head
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Spin);
        }
    }
}
