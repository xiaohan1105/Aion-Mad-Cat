using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class FallEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        public FallEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Fall, skillTemplate)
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
            {
                ((PlayerObject)effect.Effected).PlayerMoveController.EndFly(true);
            }
        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
