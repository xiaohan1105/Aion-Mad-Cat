using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class NoFlyEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        byte m_unk11;//11
        byte m_unk12;//12
        public NoFlyEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.NoFly, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArNoFly, m_elemental);
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)
                ((PlayerObject)effect.Effected).PlayerMoveController.EndFly(true);
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.CannotFly);
            effect.AbnormalState |= AbnormalState.CannotFly;
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.CannotFly);
        }
    }
}
