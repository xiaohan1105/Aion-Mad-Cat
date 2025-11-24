using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ParalyzeEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        byte m_unk11;//11
        public ParalyzeEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Paralyze, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArParalyze, m_elemental);
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.AddToEffectedContoller();
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.CreatureController.CancelCast();
            effect.Effected.MoveController.StopMove();
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Paralyze);
            effect.AbnormalState |= AbnormalState.Paralyze;
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Paralyze);
        }
    }
}
