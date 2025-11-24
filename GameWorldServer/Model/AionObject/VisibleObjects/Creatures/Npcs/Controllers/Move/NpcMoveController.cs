using AiCore.Enums;
using Common.Helpers;
using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.Ai.Enums;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Model.World.Templates.Locations;
using GameWorldServer.Model.World.Templates.Spawns;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using MathCore;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers.Move
{
    public class NpcMoveController : ACreatureMoveController
    {
        static readonly float ms_moveCheckOffest = 0.1f;
        static readonly float ms_moveOffest = 0.05f;

        #region Variables
        protected WayPoint[] m_routePoints;
        protected WayPoint m_currentPoint;
        protected Vector3F m_point;
        protected Destination m_destination;
        protected DateTime m_lastGeoUpdate;

        protected Vector3F m_storePoint;
        #endregion
        #region Properties
        public NpcObject NpcOwner => (NpcObject)m_owner;
        public ANpcAi NpcAi => (ANpcAi)m_creatureAi;
        public WayPoint CurrentPoint => m_currentPoint;
        public WayPoint[] RoutePoints { get => m_routePoints; set { m_routePoints = value; m_currentPoint = m_routePoints[0]; } }
        public Destination TargetDestination => m_destination;
        public bool IsInWayPoints => m_destination == Destination.ToWayPoint;
        public override Vector3F TargetDest => m_started ? m_targetDest : m_owner.WorldPosition.Position;
        public override float MovementSpeed => NpcOwner.IsInState(CreatureState.Attack) ? NpcOwner.NpcTemplate.MoveSpeedCombatRun : m_creatureAi.IsInState(CreatureAiState.Flee) ? NpcOwner.NpcTemplate.MoveSpeedNormalRun : NpcOwner.NpcTemplate.MoveSpeedNormalWalk;
        #endregion
        public NpcMoveController()
        {
            m_currentPoint = null;
            m_point = new Vector3F();
            m_destination = Destination.ToTarget;
            m_lastGeoUpdate = DateTime.Now;
            m_storePoint = default;
        }

        public override bool IsDestinationArrived()
        {
            if (NpcOwner.IsInState(CreatureState.Walking))
            {
                return !m_started || m_creatureAi.IsInState(CreatureAiState.Talk) || IsReachedPoint();
            }
            return true;
        }

        #region Events
        public override void OnDepatureMove()
        {
            NpcOwner.SetState(CreatureState.Walking);
            base.OnDepatureMove();
            if(m_currentPoint != null)
            {
                if (m_currentPoint.DepatureMotion != NpcAiMotionType.NoMotion)
                {
                    switch (m_currentPoint.DepatureMotion)//TODO
                    {
                        case NpcAiMotionType.Liftbox:
                            break;
                        case NpcAiMotionType.Dropbox:
                            break;
                        case NpcAiMotionType.Knee:
                            break;
                        case NpcAiMotionType.Point:
                            break;
                        case NpcAiMotionType.OnceMotion_5:
                            break;
                        case NpcAiMotionType.Nwork:
                            break;
                        default:
                            break;
                    }
                }
                if (m_currentPoint.DepatureDescription != null)
                {
                    NpcOwner.NpcController.SayToAllStr(m_currentPoint.DepatureDescription);
                }
            }
        }

        public override void OnArrivalMove()
        {
            if (m_creatureAi.IsInState(CreatureAiState.Talk))
            {
                StopMove();
                return;
            }
            if (IsInWayPoints)
            {
                m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.ArrivedAtWaypoint, AiEnv.Default(m_creatureAi.Owner));
            }
            else
            {
                base.OnArrivalMove();
            }
            OnSuccessMove();
            if (m_currentPoint != null && m_currentPoint.ArrivalMotion != NpcAiMotionType.NoMotion)
            {
                switch (m_currentPoint.DepatureMotion)//TODO
                {
                    case NpcAiMotionType.Liftbox:
                        break;
                    case NpcAiMotionType.Dropbox:
                        break;
                    case NpcAiMotionType.Knee:
                        break;
                    case NpcAiMotionType.Point:
                        break;
                    case NpcAiMotionType.OnceMotion_5:
                        break;
                    case NpcAiMotionType.Nwork:
                        break;
                    default:
                        break;
                }
            }

            if (m_destination == Destination.ToSpawnPoint)
            {
                m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.EnterReturnSp, AiEnv.Default(m_creatureAi.Owner));
            }
            if (m_destination == Destination.ToRandomPoint)
            {
                m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.StopToRandomMove, AiEnv.Default(m_creatureAi.Owner));
            }
        }

        public override void OnStopMove()
        {
            NpcOwner.UnSetState(CreatureState.Walking);
            if (m_destination == Destination.ToRandomPoint)
            {
                m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.StopToRandomMove, AiEnv.Default(m_creatureAi.Owner));
            }
            base.OnStopMove();
        }
        public void OnSuccessMove()
        {
            switch (m_destination)
            {
                case Destination.ToTarget:
                    NpcAi.SuccessAction(AiWalkService.GotoTarget);
                    break;
                case Destination.ToWayPoint:
                    NpcAi.SuccessAction(AiWalkService.GotoNextWayPoint);
                    break;
                case Destination.ToPoint:
                    NpcAi.SuccessAction(AiWalkService.GotoPoint);
                    NpcAi.SuccessAction(AiWalkService.GotoStoragePoint);
                    break;
                case Destination.ToSpawnPoint:
                    NpcAi.SuccessAction(AiWalkService.GotoSpawnPoint);
                    break;
                case Destination.ToRandomPoint:
                    NpcAi.SuccessAction(AiWalkService.GotoRandomPoint);
                    break;
                default:
                    break;
            }
        }

        #endregion
        #region Actions
        public override void StopMove()
        {
            if (m_started)
            {
                ResetMove();
                OnStopMove();
                SetAndSendStopMove();
                MoveTaskManager.Instance.Remove(NpcOwner);
            }
        }
        public void ResetMove()
        {
            m_started = false;
            m_point = Vector3F.Zero;
            m_targetDest = Vector3F.Zero;
        }

        public void StoreStep()
        {
            m_storePoint = m_owner.WorldPosition.Position;
        }

        public void MoveToStoredPoint()
        {
            MoveToPoint(m_storePoint);//TODO Path finding
        }

        public void AddIdleTimer(SimpleTask task)
        {
            m_idleTimer?.Deactivate();
            m_idleTimer = task;
        }
        public void ChooseNextStep()
        {
            if (m_routePoints == null)
            {
                AiWalkService.StopWalking(m_creatureAi);
                return;
            }
            var nextPoint = m_routePoints[0];
            if (m_routePoints.Length > m_currentPoint.Index + 1)
            {
                nextPoint = m_routePoints[m_currentPoint.Index + 1];
            }
            RouteStep(nextPoint);
            if (m_currentPoint.DragonSpawnName != null && NpcOwner.SpawnLocation is SpawnLocation && ((SpawnLocation)NpcOwner.SpawnLocation).Territory.AbyssInfos.AbyssCarrierSpawnName != m_currentPoint.DragonSpawnName)
            {
                ChooseNextStep();
                return;
            }
            //if (m_currentPoint.MoveNextMotionType != NpcAiMoveNextMotionType.DefaultMotion)//TODO
            //{
            //    switch (m_currentPoint.MoveNextMotionType)
            //    {
            //        case NpcAiMoveNextMotionType.Walkbox:
            //            break;
            //        case NpcAiMoveNextMotionType.DefaultNwalkMotion:
            //        case NpcAiMoveNextMotionType.ExtendedNwalkMotion_2:
            //        case NpcAiMoveNextMotionType.ExtendedNwalkMotion_3:
            //        case NpcAiMoveNextMotionType.ExtendedNwalkMotion_4:
            //        case NpcAiMoveNextMotionType.ExtendedNwalkMotion_5:
            //            m_forceMovementMask = MovementMask.NpcWalkFast;
            //            break;
            //        case NpcAiMoveNextMotionType.DefaultNrunMotion:
            //        case NpcAiMoveNextMotionType.ExtendedNrunMotion_1:
            //        case NpcAiMoveNextMotionType.ExtendedNrunMotion_2:
            //        case NpcAiMoveNextMotionType.ExtendedNrunMotion_3:
            //        case NpcAiMoveNextMotionType.ExtendedNrunMotion_4:
            //        case NpcAiMoveNextMotionType.ExtendedNrunMotion_5:
            //            m_forceMovementMask = MovementMask.NpcRunFast;
            //            break;
            //        case NpcAiMoveNextMotionType.DefaultCrunMotion:
            //        case NpcAiMoveNextMotionType.ExtendedCrunMotion_1:
            //        case NpcAiMoveNextMotionType.ExtendedCrunMotion_2:
            //        case NpcAiMoveNextMotionType.ExtendedCrunMotion_3:
            //        case NpcAiMoveNextMotionType.ExtendedCrunMotion_4:
            //        case NpcAiMoveNextMotionType.ExtendedCrunMotion_5:
            //            m_forceMovementMask = MovementMask.NpcRunSlow;
            //            break;
            //        default:
            //            break;
            //    }
            //}
        }
        public override void MoveToDestination()
        {
            if (NpcOwner.CreatureStats.AlreadyDespawn)
            {
                StopMove();
                return;
            }
            if(!CanMove())
            {
                if (m_started)
                {
                    m_started = false;
                    SetAndSendStopMove();
                    OnStopMove();
                }
                UpdateLastMove();
                return;
            }
            else if (!m_started)
            {
                m_started = true;
                m_movementMask = MovementMask.NpcStartMove;
                m_owner.SendPacketNearbyObjects(new SP_Move(NpcOwner));
                OnDepatureMove();
            }

            if (!m_started)
            {
               Log.Ai($"Started false Event: {Owner}");
            }
            switch (m_destination)
            {
                case Destination.ToTarget:
                    if (!(m_owner.Target is ACreatureObject)) return;
                    if (GameMathHelper.GetDistance(m_owner.Target, m_owner) > ms_moveCheckOffest)
                    {
                        m_point = m_owner.Target.WorldPosition.Position;
                    }
                    MoveToLocation();
                    break;
                case Destination.ToWayPoint:
                case Destination.ToPoint:
                    MoveToLocation();
                    break;
                default:
                    break;
            }
            UpdateLastMove();
        }
        public bool CanMove()
        {
            if (!m_owner.WorldPosition.Spawned)
            {
                return false;
            }
            if (NpcOwner.CreatureController.CreatureAi.IsInState(CreatureAiState.Casting))
            {
                return false;
            }
            if (NpcOwner.EffectController.IsAbnormalState(AbnormalState.CannotMove))
            {
                return false;
            }
            return true;
        }
        public bool IsReachedPoint() => MathHelper.GetDistance(m_owner.WorldPosition.Position, m_point) < ms_moveOffest;
        public void MoveToTarget()
        {
            if (!m_started)
            {
                m_started = true;
                m_destination = Destination.ToTarget;
                UpdateLastMove();
                OnDepatureMove();
                MoveTaskManager.Instance.Add(NpcOwner);
            }
        }
        public void MoveToPoint(Vector3F point)
        {
            m_destination = Destination.ToPoint;
            if (!m_started)
            {
                m_started = true;
            }
            if (point != m_point)
            {
                m_point = point;
                UpdateLastMove();
                OnDepatureMove();
                MoveTaskManager.Instance.Add(NpcOwner);
            }
        }
        public void MoveToSpawnPoint()
        {
            if (!m_started)
            {
                m_started = true;
                m_destination = Destination.ToSpawnPoint;
                m_point = NpcOwner.SpawnPoint;
                UpdateLastMove();
                OnDepatureMove();
                MoveTaskManager.Instance.Add(NpcOwner);
            }
        }
        public void MoveToNextPoint()
        {
            if (!m_started)
            {
                m_started = true;
                m_destination = Destination.ToWayPoint;
                UpdateLastMove();
                OnDepatureMove();
                MoveTaskManager.Instance.Add(NpcOwner);
            }
        }
        protected void MoveToLocation()
        {
            Vector3F ownerPos = m_owner.WorldPosition.Position;
            bool directionChanged = m_point != m_targetDest;
            if (directionChanged)
            {
                m_heading = (byte)(MathHelper.RadianToDegree(MathF.Atan2(m_point.Y - ownerPos.Y, m_point.X - ownerPos.X)) / 3);
            }
            if (m_point.X == 0 && m_point.Y == 0)
            {
                m_point = NpcOwner.SpawnPoint;
            }
            m_targetDest = m_point;

            float currentSpeed = NpcOwner.MoveController.MovementSpeed;
            float futureDistPassed = currentSpeed * (Utility.CurrentUnixMillisec - m_lastMoveUpdate) / 1000f;
            float dist = MathHelper.GetDistance(ownerPos, m_targetDest);
            if (dist == 0)
            {
                return;
            }

            if (futureDistPassed > dist) futureDistPassed = dist;

            Vector3F newPos = (m_targetDest - ownerPos) * (futureDistPassed / dist) + ownerPos;

            if (ownerPos.X == newPos.X && ownerPos.Y == newPos.Y) return;

            if (m_lastGeoUpdate < DateTime.Now)
            {
                var geoZ = m_owner.WorldPosition.LevelInstance.WorldMapParent.WorldMapGeo.GetZ(newPos.X, newPos.Y, newPos.Z, -1, m_owner.WorldPosition.InstanceId);
                if (MathF.Abs(newPos.Z - geoZ) > 1)
                    directionChanged = true;
                newPos.Z = geoZ;
                m_lastGeoUpdate = DateTime.Now.AddSeconds(1);
            }

            if (ownerPos == NpcOwner.SpawnPoint) m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.LeaveReturnSp, AiEnv.Default(m_creatureAi.Owner));

            MovementMask newMask = GetMoveMask(directionChanged);
            WorldService.Instance.UpdatePosition(m_owner, newPos, m_heading, false);

            if (newMask != m_movementMask)
            {
                m_movementMask = newMask;
                m_owner.SendPacketNearbyObjects(new SP_Move(NpcOwner));
            }
        }
        private MovementMask GetMoveMask(bool directionChanged)
        {
            if (directionChanged)
            {
                return MovementMask.NpcStartMove;
            }
            MovementMask mask = NpcAi.MoveType.GetMoveMask();
            if (mask != MovementMask.Immediate) return mask;
            if (m_destination == Destination.ToSpawnPoint)
                return MovementMask.NpcRunFast;
            if (m_destination == Destination.ToWayPoint)
                return MovementMask.NpcWalkFast;
            return mask;
        }
        public void RouteStep(WayPoint nextStep)
        {
            m_currentPoint = nextStep;
            m_point = m_currentPoint.Position;
            m_point.Z = m_owner.WorldPosition.LevelInstance.WorldMapParent.WorldMapGeo.GetZ(m_point.X, m_point.Y, m_point.Z, -1, m_owner.WorldPosition.InstanceId);
            m_destination = Destination.ToWayPoint;
        }
        #endregion
        public enum Destination
        {
            ToTarget,
            ToWayPoint,
            ToPoint,
            ToSpawnPoint,
            ToRandomPoint
        }
    }
}
