using Common.Helpers;
using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;
using MathCore;
using MathCore.Bounding.Collison;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class RandomMoveLocEffectTemplate : AEffectTemplate
    {
        short m_direction;//1
        short m_distance;//2
        public RandomMoveLocEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.RandomMoveLoc, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            short.TryParse(Reserveds[1], out m_direction);
            short.TryParse(Reserveds[2], out m_distance);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            if(effect.Effected is PlayerObject player && player.PlayerController.RideInRobot)
            {
                effect.DashState = DashState.RobotMoveLocation;
            }
            else
            {
                effect.DashState = DashState.RandomMoveLocation;
            }

            effect.EffectMoveType = EffectMoveType.MoveBehind;

            float radian = MathHelper.DegreeToRadian(GameMathHelper.HeadingToDegree(effect.Effected.WorldPosition.Heading));
            Vector2F newLoc = new Vector2F(MathF.Cos(MathF.PI * m_direction + radian) * m_distance, MathF.Sin(MathF.PI * m_direction + radian) * m_distance);
            newLoc.X += effect.Effected.WorldPosition.X;
            newLoc.Y += effect.Effected.WorldPosition.Y;
            var result = WorldService.Instance.Collisions(effect.Effected, new Vector3F(newLoc, effect.Effected.WorldPosition.Z), m_distance, effect.Effected is PlayerObject ? ((PlayerObject)effect.Effected).IsFlying : false, false, CollisionIntention.Physical, CollisionIntention.Door, CollisionIntention.Walk);

            var targetLoc = result.ClosestCollision?.ContactPoint ?? new Vector3F(newLoc, effect.Effected.WorldPosition.Z);

            effect.TargetLocation = targetLoc;
            effect.OwnerSkill.TargetLocation = targetLoc;

            effect.TargetHeading = effect.Effected.WorldPosition.Heading;
            effect.OwnerSkill.TargetHeading = effect.Effected.WorldPosition.Heading;

            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {

        }

        public override void EndEffect(SkillEffect effect)
        {
            
        }
    }
}
