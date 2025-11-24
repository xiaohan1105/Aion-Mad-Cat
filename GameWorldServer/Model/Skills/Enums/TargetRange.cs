using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Model.Skills.Enums
{
    public enum TargetRange
    {
        None,
        OnlyOne,
        Party,
        Alliance,
        Guild,
        Area,
        Point,
        Point_Area,
        Party_WithPet,
        Alliance_WithPet,
    }

    public static class TargetRangeFunctions
    {
        public static IEnumerable<ACreatureObject> GetTargets(this TargetRange targetRange, ACreatureObject creature)
        {
            List<ACreatureObject> targets = new List<ACreatureObject>();
            switch (targetRange)
            {
                case TargetRange.OnlyOne:
                    targets.Add(creature.Target as ACreatureObject);
                    break;
                case TargetRange.Party:
                    break;
                case TargetRange.Alliance:
                    break;
                case TargetRange.Guild:
                    break;
                case TargetRange.Area:
                    break;
                case TargetRange.Point:
                    break;
                case TargetRange.Point_Area:
                    break;
                case TargetRange.Party_WithPet:
                    break;
                case TargetRange.Alliance_WithPet:
                    break;
                default:
                    break;
            }
            return targets;
        }
    }
}
