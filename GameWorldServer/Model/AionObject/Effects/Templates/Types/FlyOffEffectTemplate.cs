using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class FlyOffEffectTemplate : AEffectTemplate
    {
        byte m_distance;//4
        MagicalElement m_elemental;//10
        public FlyOffEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.FlyOff, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            byte.TryParse(Reserveds[4], out m_distance);
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            if (GameMathHelper.GetDistance(effect.Effector, effect.Effected) > m_distance) return false;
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
