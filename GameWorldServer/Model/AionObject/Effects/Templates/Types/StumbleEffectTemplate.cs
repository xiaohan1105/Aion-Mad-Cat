using System;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using Common.Helpers;
using GameWorldServer.Helpers;
using GameWorldServer.Model.World.Services;
using MathCore.Bounding.Collison;
using MathCore;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class StumbleEffectTemplate : AEffectTemplate
    {

        MagicalElement m_elemental;//10
        public StumbleEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Stumble, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            if (effect.Effected.EffectController.HasPhysicalState || !CalculateImmuniteEffect(effect, StatType.ArStumble, m_elemental)) return false;

            float dir = effect.Effected is PlayerObject ? 1.5f : 0.5f;
            float rad = MathHelper.DegreeToRadian(GameMathHelper.HeadingToDegree(effect.Effector.WorldPosition.Heading));

            Vector3F newPos = new Vector3F(MathF.Cos(rad) * dir, MathF.Sin(rad) * dir, effect.Effected.WorldPosition.Z - 0.4f);

            var collisions = WorldService.Instance.Collisions(effect.Effected, newPos, false, CollisionIntention.Physical, CollisionIntention.Door, CollisionIntention.Walk);

            effect.TargetLocation = collisions.ClosestCollision?.ContactPoint ?? newPos;

            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            if (!effect.Effected.EffectController.IsAbnormalState(AbnormalState.OpenAerial) && !effect.Effected.EffectController.IsAbnormalState(AbnormalState.CannotMove))
            {
                effect.AddToEffectedContoller();
            }
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Stumble);
            effect.AbnormalState |= AbnormalState.Stumble;
            effect.EffectMoveType = EffectMoveType.Stumble;

            if (effect.Effected is PlayerObject && effect.Effected.IsInState(CreatureState.Gliding))
            {
                ((PlayerObject)effect.Effected).PlayerMoveController.EndFly(true);
            }

            effect.Effected.EffectController.RemoveType(EffectType.Paralyze, true);

            effect.Effected.CreatureController.CancelCast();

            effect.Effected.MoveController.StopMove();

            WorldService.Instance.UpdatePosition(effect.Effected, effect.TargetLocation, effect.Effected.WorldPosition.Heading);

            effect.Effected.MoveController.OnForcedMove(effect.Effector, effect.TargetLocation, (byte)effect.EffectMoveType);
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Stumble);
        }
    }
}
