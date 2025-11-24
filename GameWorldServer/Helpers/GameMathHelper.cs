using Common.Helpers;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.Skills.Enums;
using MathCore;
using System;

namespace GameWorldServer.Helpers
{
    public class GameMathHelper
    {
        public static float GetDistance(VisibleObject obj1, VisibleObject obj2)
        {
            return MathHelper.GetDistance(obj1.WorldPosition.X, obj1.WorldPosition.Y, obj1.WorldPosition.Z, obj2.WorldPosition.X, obj2.WorldPosition.Y, obj2.WorldPosition.Z);
        }
        public static float GetDistance(VisibleObject obj1, Vector3F position)
        {
            return MathHelper.GetDistance(obj1.WorldPosition.X, obj1.WorldPosition.Y, obj1.WorldPosition.Z, position.X, position.Y, position.Z);
        }
        public static byte DegreeToHeading(short deg)
        {
            return (byte)(deg / 3f);
        }
        public static float HeadingToDegree(byte heading)
        {
            return (float)(heading * 3f);
        }
        public static float GetAngleToTarget(VisibleObject object1, VisibleObject object2)
        {
            float angleObject1 = object1.WorldPosition.Heading * 3 - 180;
            if (angleObject1 < 0)
            {
                angleObject1 += 360;
            }
            float angleObject2 = MathHelper.CalculateAngleFrom(object1.WorldPosition.X, object1.WorldPosition.Y, object2.WorldPosition.X, object2.WorldPosition.Y);
            float angleDiff = angleObject1 - angleObject2 - 180;
            if (angleDiff < 0)
            {
                angleDiff += 360;
            }
            return angleDiff;
        }
        public static bool IsInRange(VisibleObject object1, VisibleObject object2, float range)
        {
            if (object1 == null || object2 == null || object1.WorldPosition.WorldId != object2.WorldPosition.WorldId || object1.WorldPosition.InstanceId != object2.WorldPosition.InstanceId)
            {
                return false;
            }

            int dx = (int)(object2.WorldPosition.X - object1.WorldPosition.X);
            int dy = (int)(object2.WorldPosition.Y - object1.WorldPosition.Y);
            return dx * dx + dy * dy < (int)(range * range);
        }
        public static bool IsIn3dRange(VisibleObject object1, VisibleObject object2, float range)
        {
            if (object1 == null || object2 == null || object1.WorldPosition.WorldId != object2.WorldPosition.WorldId || object1.WorldPosition.InstanceId != object2.WorldPosition.InstanceId)
            {
                return false;
            }

            Vector3F d = object2.WorldPosition.Position - object1.WorldPosition.Position;
            return Vector3F.DotProduct(d, d) < range * range;
        }

        public static bool IsInAngle(VisibleObject object1, VisibleObject object2, float range, float angle, TargetRangeDir dir = TargetRangeDir.Front)
        {
            if (object1 == null || object2 == null || object1.WorldPosition.WorldId != object2.WorldPosition.WorldId || object1.WorldPosition.InstanceId != object2.WorldPosition.InstanceId)
            {
                return false;
            }
            float rad = MathHelper.DegreeToRadian(object1.WorldPosition.Heading * 3f);
            float dx = MathF.Cos(MathF.PI * (int)dir + rad) * range;
            float dy = MathF.Sin(MathF.PI * (int)dir + rad) * range;

            Vector3F targetDir = object2.WorldPosition.Position - object1.WorldPosition.Position;

            float rangeSqr = range * range;

            float dot = targetDir.X * dx + targetDir.Y * dy;
            if (dot < 0.0f || dot > rangeSqr)
            {
                return false;
            }
            
            return MathF.Abs(Vector3F.DotProduct(targetDir, targetDir) - dot * dot / rangeSqr) <= angle;
        }

        public static bool IsInAttackRange(ACreatureObject attacker, ACreatureObject target)
        {
            if (attacker == null || target == null || attacker.WorldPosition.WorldId != target.WorldPosition.WorldId || attacker.WorldPosition.InstanceId != target.WorldPosition.InstanceId)
            {
                return false;
            }
            float offset = 0f, range = (attacker.CreatureStats.AttackRange.Value / 1000f) + 1f;

            offset += attacker.CreatureTemplate.BoundRadius.Collision;
            offset += target.CreatureTemplate.BoundRadius.Collision;

            if (attacker.MoveController.InMove) offset += 3f;
            if (target.MoveController.InMove) offset += 3f;

            return ((GetDistance(attacker, target) - offset) <= range);
        }

        public static Vector3F GetRandomPointInRange(Vector3F position, int range)
        {
            float rad = MathHelper.DegreeToRadian(Utility.Random.Next(360));
            return new Vector3F(position.X + MathF.Cos(MathF.PI * rad) * range, position.Y + MathF.Sin(MathF.PI * rad) * range, position.Z);
        }
    }
}
