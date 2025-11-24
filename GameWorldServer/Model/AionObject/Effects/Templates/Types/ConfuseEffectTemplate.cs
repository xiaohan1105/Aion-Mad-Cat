using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ConfuseEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        byte m_unk11;//11
        public ConfuseEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Confuse, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArConfuse, m_elemental);
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Confuse);
            effect.AbnormalState |= AbnormalState.Confuse;
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Confuse);
        }
    }
}
