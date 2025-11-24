using Common.Helpers;
using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.World.Services;
using MathCore;
using MathCore.Bounding.Collison;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class PulledEffectTemplate : AEffectTemplate
    {

        MagicalElement m_elemental;//10
        public PulledEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Pulled, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            if (!CalculateImmuniteEffect(effect, StatType.ArPulled, m_elemental)) return false;

            float rad = MathHelper.DegreeToRadian(GameMathHelper.HeadingToDegree(effect.Effector.WorldPosition.Heading));
            Vector3F newPos = effect.Effected.WorldPosition.Position + new Vector3F(MathF.Cos(rad), MathF.Sin(rad), .25f);

            var collisions = WorldService.Instance.Collisions(effect.Effected, newPos, false, CollisionIntention.Physical, CollisionIntention.Door, CollisionIntention.Walk);

            effect.TargetLocation = collisions.ClosestCollision?.ContactPoint ?? newPos;

            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.CannotMove);
            effect.AbnormalState |= AbnormalState.CannotMove;
            effect.EffectMoveType = EffectMoveType.Pull;
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.CannotMove);
        }
    }
}
