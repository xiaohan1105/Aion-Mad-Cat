using AiCore.Enums;
using AiCore.Templates.Enums;
using Common.Helpers;
using Common.Utilities;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.World.Templates;
using GameWorldServer.Model.World.Templates.Locations;
using MathCore;
using static GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers.Move.NpcMoveController;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services
{
    public sealed class AiWalkService
    {
        public static bool StartWalking(ANpcAi npcAi, byte stepI = 0)
        {
            npcAi.SetState(CreatureAiState.Walking);
            npcAi.UnSetState(CreatureAiState.Idle);

            NpcObject npc = npcAi.Owner as NpcObject;

            npc.MoveController.OnDepatureMove();
            var wayPoints = npc.WorldPosition.LevelInstance.WorldMapParent.WorldTemplate.WayPointList;

            if (wayPoints != null && wayPoints.WayPointByName.ContainsKey(npc.WayPathName))
            {
                var wayPath = wayPoints.WayPointByName[npc.WayPathName];
                StartRouteWalking(npcAi, wayPath, stepI);
            }
            else
            {
                //Random Walk
                //creatureAi.SetStatusIfNot(CreatureAiStatus.GotoPoint);
                return false;
            }
            return true;
        }

        public static bool HasWalkRoutes(ACreatureAi creatureAi)
        {
            if (creatureAi.Owner is NpcObject)
                return ((NpcObject)creatureAi.Owner).HasWalkRoutes;
            return false;
        }

        public static void GotoNextWayPoint(ANpcAi npcAi)
        {
            npcAi.UnSetState(CreatureAiState.GotoPoint);
            npcAi.SetState(CreatureAiState.GotoWayPoint);
            npcAi.AddAction(a =>
            {
                var npcOwner = npcAi.NpcOwner;
                if (npcOwner.MoveController.IsIdleTimer) return;
                if (npcOwner.NpcMoveController.CurrentPoint.StayDuration == 0)
                {
                    npcOwner.NpcMoveController.ResetMove();
                    npcOwner.NpcMoveController.ChooseNextStep();
                    npcOwner.NpcMoveController.MoveToNextPoint();
                }
                else
                {
                    npcOwner.NpcMoveController.ResetMove();
                    npcOwner.NpcMoveController.ChooseNextStep();
                    npcOwner.MoveController.StayIdle(npcOwner.NpcMoveController.CurrentPoint.StayDuration);
                }
                a.Status = AiActionStatus.Running;
            },
            EventActionCategory.Planned, a =>
            {
                npcAi.MoveType = MoveType.MovetypeNotSpecified;
                npcAi.NpcOwner.NpcMoveController.StopMove();
            });
        }
        public static void GotoPoint(ANpcAi npcAi, Vector3F position)
        {
            npcAi.UnSetState(CreatureAiState.GotoWayPoint);
            npcAi.SetState(CreatureAiState.GotoPoint);
            npcAi.AddAction(a =>
            {
                var npcOwner = npcAi.NpcOwner;
                npcOwner.NpcMoveController.MoveToPoint(position);
                a.Status = AiActionStatus.Running;
            },
            EventActionCategory.Direct, a =>
            {
                npcAi.MoveType = MoveType.MovetypeNotSpecified;
                npcAi.NpcOwner.NpcMoveController.StopMove();
            });
        }
        public static void GotoSpawnPoint(ANpcAi npcAi)
        {
            npcAi.UnSetState(CreatureAiState.GotoWayPoint);
            npcAi.SetState(CreatureAiState.GotoPoint);
            npcAi.AddAction(a =>
            {
                var npcOwner = npcAi.NpcOwner;
                npcOwner.NpcMoveController.MoveToSpawnPoint();
                a.Status = AiActionStatus.Running;
            },
            EventActionCategory.Direct, a =>
            {
                npcAi.MoveType = MoveType.MovetypeNotSpecified;
                npcAi.NpcOwner.NpcMoveController.StopMove();
            });
        }
        public static void GotoStoragePoint(ANpcAi npcAi)
        {
            npcAi.UnSetState(CreatureAiState.GotoWayPoint);
            npcAi.SetState(CreatureAiState.GotoPoint);
            npcAi.AddAction(a =>
            {
                var npcOwner = npcAi.NpcOwner;
                npcOwner.NpcMoveController.MoveToStoredPoint();
                a.Status = AiActionStatus.Running;
            },
            EventActionCategory.Direct, a =>
            {
                npcAi.MoveType = MoveType.MovetypeNotSpecified;
                npcAi.NpcOwner.NpcMoveController.StopMove();
            });
        }
        public static void GotoTarget(ANpcAi npcAi)
        {
            npcAi.UnSetState(CreatureAiState.GotoWayPoint);
            npcAi.SetState(CreatureAiState.GotoPoint);
            npcAi.AddAction(a =>
            {
                var npcOwner = npcAi.NpcOwner;
                npcOwner.NpcMoveController.MoveToTarget();
                a.Status = AiActionStatus.Running;
            },
            EventActionCategory.Direct, a =>
            {
                npcAi.MoveType = MoveType.MovetypeNotSpecified;
                npcAi.NpcOwner.NpcMoveController.StopMove();
            });
        }
        public static void GotoRandomPoint(ANpcAi npcAi)
        {
            //TODO random move
        }
        public static void StopWalking(ACreatureAi creatureAi)
        {
            if (creatureAi is ANpcAi npcAi)
            {
                switch (npcAi.NpcOwner.NpcMoveController.TargetDestination)
                {
                    case Destination.ToTarget:
                        npcAi.FailedAction(AiWalkService.GotoTarget);
                        break;
                    case Destination.ToWayPoint:
                        npcAi.FailedAction(AiWalkService.GotoNextWayPoint);
                        break;
                    case Destination.ToPoint:
                        npcAi.FailedAction(AiWalkService.GotoPoint);
                        npcAi.FailedAction(AiWalkService.GotoStoragePoint);
                        break;
                    case Destination.ToSpawnPoint:
                        npcAi.FailedAction(AiWalkService.GotoSpawnPoint);
                        break;
                    case Destination.ToRandomPoint:
                        npcAi.FailedAction(AiWalkService.GotoRandomPoint);
                        break;
                    default:
                        break;
                }
            }

            AiEmoteService.StopWalkingEmote(creatureAi.Owner);
            creatureAi.Owner.MoveController.StopMove();

            creatureAi.SetState(CreatureAiState.Idle);

            creatureAi.UnSetState(CreatureAiState.GotoPoint);
            creatureAi.UnSetState(CreatureAiState.GotoWayPoint);
        }

        private static void StartRouteWalking(ACreatureAi creatureAi, WayPosition wayTemplate, byte stepI)
        {
            var points = wayTemplate.Points;
            if (creatureAi.Owner is NpcObject npcOwner)
            {
                creatureAi.SetState(CreatureAiState.GotoWayPoint);

                var nextStep = stepI != 0 ? wayTemplate.Points[stepI] : FindNextRouteStep(creatureAi.Owner as NpcObject, points);
                if (nextStep == null)
                {
                    Log.Warn($"Anything wrong to {npcOwner.WayPathName}");
                    return;
                }
                npcOwner.NpcMoveController.RoutePoints = points;
                npcOwner.NpcMoveController.RouteStep(nextStep);
                AiEmoteService.StartWalkingEmote(creatureAi.Owner as NpcObject, ((ANpcAi)creatureAi).MoveType);
                GotoNextWayPoint(creatureAi as ANpcAi);
            }
        }
        private static WayPoint FindNextRouteStep(NpcObject npc, WayPoint[] route)
        {
            var currentPoint = npc.NpcMoveController.CurrentPoint;
            WayPoint next;
            if (currentPoint != null)
            {
                next = FindNextRouteStepAfterPause(npc, route, currentPoint);
            }
            else
            {
                next = FindClosestRouteStep(npc, route);
            }
            return next;
        }
        private static WayPoint FindClosestRouteStep(NpcObject owner, WayPoint[] route)
        {
            float closestDist = 0f;
            Vector3F pos = owner.WorldPosition.Position;
            WayPoint nextStep = null;

            //if (owner.getWalkerGroup() != null)
            //{
            //    // always choose the 1st step, not the last which is close enough
            //    if (owner.getWalkerGroup().getGroupStep() < 2)
            //    {
            //        nextStep = route.get(0);
            //    }
            //    else
            //    {
            //        nextStep = route.get(owner.getWalkerGroup().getGroupStep() - 1);
            //    }
            //}
            //else
            //{
            WayPoint step;
            for (int i = 0; i < route.Length; i++)
            {
                step = route[i];
                float stepDist = MathHelper.GetDistance(pos, step.Position);
                if (closestDist == 0 || stepDist < closestDist)
                {
                    closestDist = stepDist;
                    nextStep = step;
                }
            }
            //}
            return nextStep;
        }
        private static WayPoint FindNextRouteStepAfterPause(NpcObject owner, WayPoint[] route, WayPoint currentPoint)
        {
            double stepDist = MathHelper.GetDistance(owner.WorldPosition.Position, currentPoint.Position);
            if (stepDist < 1)
            {
                if(route.Length <= currentPoint.Index + 1)
                    return route[0];
                return route[currentPoint.Index + 1];
            }
            return currentPoint;
        }

        public static void TargetTooFar(ANpcAi npcAi)
        {
            npcAi.Owner.MoveController.OnMove();
            if (npcAi.IsInState(CreatureAiState.Attack))
            {
                if (GameMathHelper.IsInAttackRange(npcAi.Owner, npcAi.Owner.CreatureTarget))
                {
                    npcAi.NpcOwner.NpcMoveController.StopMove();
                    AiAttackService.AttackAction(npcAi);
                    return;
                }
                if (AiAttackService.CheckGiveupDistance(npcAi))
                {
                    AiAttackService.GiveupAttack(npcAi);
                    return;
                }
                if (npcAi.NpcOwner.SupportedMove)
                {
                    npcAi.UnSetState(CreatureAiState.GotoWayPoint);
                    npcAi.SetState(CreatureAiState.GotoPoint);
                    npcAi.NpcOwner.NpcMoveController.MoveToTarget();
                    return;
                }
                AiAttackService.GiveupAttack(npcAi);
            }
        }
        public static void TargetArrived(ANpcAi npcAi)
        {
            npcAi.Owner.MoveController.OnMove();
            if (npcAi.IsInState(CreatureAiState.GotoPoint))
            {
                if (npcAi.IsInState(CreatureAiState.Attack))
                {
                    npcAi.NpcOwner.NpcMoveController.StopMove();
                    AiAttackService.AttackAction(npcAi);
                }
            }
        }
    }
}
