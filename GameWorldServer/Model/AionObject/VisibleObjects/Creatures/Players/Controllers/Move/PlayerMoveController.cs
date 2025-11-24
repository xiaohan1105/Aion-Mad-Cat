using Common.Helpers;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.World.Level;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using MathCore;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Move
{
    public class PlayerMoveController : ACreatureMoveController
    {
        #region Variables
        protected readonly static int FlyReuseTime = 10000;
        protected ActionObserver m_glideObserver;
        protected bool m_sendMovePacket;
        protected float m_fallDistance;
        protected float m_lastFallZ;
        protected AirlineFlyPath m_airlineFlyPath;
        #endregion
        #region Protecteds
        public PlayerObject Player => (PlayerObject)m_owner; 
        public override float MovementSpeed
        {
            get
            {
                var speedStat = Player.IsInState(CreatureState.Flying) ? Player.PlayerStats.FlySpeed : Player.CreatureStats.Speed;
                if (Player.PlayerController.OnRide)
                {
                    return Player.IsInState(CreatureState.Flying) ? Player.PlayerController.RideTemplate.FlySpeed : Player.PlayerController.Sprinting ? Player.PlayerController.RideTemplate.SprintSpeed : Player.PlayerController.RideTemplate.MoveSpeed;
                }
                else if (Player.FlyState == PlayerFlyState.BoostFly)
                {
                    return (Player.PlayerStats.FlyBoostSpeed.Value + speedStat.Value) / 1000f;//TODO
                }
                return speedStat.Value / 1000f;
            }
        }
        public bool IsInAirlineFly => m_airlineFlyPath != null;
        public AirlineFlyPath AirlineFlyPath => m_airlineFlyPath;
        #endregion
        public PlayerMoveController()
        {
            m_sendMovePacket = true;
            m_movementHeading = -1;

            m_glideObserver = ActionObserver.CreateAbnormalStatusSettedAction((status) => { if (status.HasFlag(AbnormalState.CannotMove)) StopGliding(true); });
        }
        #region Events
        public override void OnDepatureMove()
        {
            InMove = true;
            PlayerMoveTaskManager.Instance.Add(Player);
            base.OnDepatureMove();
        }

        public override void OnMove()
        {
            m_owner.ObserverController.NotifyMoveObservers();
            base.OnMove();
        }
        public void OnFlyMoveAirline(Vector3F newPosition, byte flightPathGroupId, int distance)
        {
            if (Player.IsInState(CreatureState.Flying))
            {
                WorldService.Instance.UpdatePosition(m_owner, newPosition);
                UpdateLastMove();
                if(m_airlineFlyPath != null)
                    m_airlineFlyPath.Distance = distance;
            }
        }
        public override void OnStopMove()
        {
            PlayerMoveTaskManager.Instance.Remove(Player);
            m_owner.ObserverController.NotifyMoveObservers();
            InMove = false;
            //TODO cancel skill and item
            base.OnStopMove();
        }
        public void OnAirlineStop()
        {
            Player.UnSetState(CreatureState.Flying);
            Player.SetState(CreatureState.Active);
            m_airlineFlyPath = null;
        }
        #endregion
        #region Actions
        public override void StartMovingToDestination()
        {
            UpdateLastMove();
            if (Player.EffectController.IsAbnormalState(AbnormalState.Fear) && !m_started)
            {
                m_started = true;
                m_movementMask = MovementMask.NpcStartMove;
                SendForcedMovePacket();
                PlayerMoveTaskManager.Instance.Add(Player);
            }
        }
        public override void MoveToDestination()
        {
            //TODO perform move
            //if (m_sendMovePacket && Player.EffectController.IsAbnormalStatus(AbnormalState.Fear))
            //{
            //    SendForcedMovePacket();
            //}
            Vector3F ownerPos = m_owner.WorldPosition.Position;
            float currentSpeed = Player.MoveController.MovementSpeed;
            float futureDistPassed = currentSpeed * (Utility.CurrentUnixMillisec - LastMoveUpdate) / 1000f;
            float dist = MathHelper.GetDistance(m_owner.WorldPosition.Position, m_targetDest);

            if (dist == 0) return;

            if (futureDistPassed > dist) futureDistPassed = dist;

            Vector3F newVector = (m_targetDest - ownerPos) * (futureDistPassed / dist) + ownerPos;

            WorldService.Instance.UpdatePosition(m_owner, newVector, m_heading, false);

            UpdateLastMove();
        }

        public override void SetNewDirection(Vector3F pos2)
        {
            if (m_targetDest != pos2)
            {
                m_sendMovePacket = true;
            }
            m_targetDest = pos2;

            float h = MathHelper.CalculateAngleFrom(m_owner.WorldPosition.X, m_owner.WorldPosition.Y, m_targetDest.X, m_targetDest.Y);
            if (h != 0)
            {
                byte value = (byte)((m_heading * 3f - h) / 45f);
                if (value < 0)
                {
                    value += 8;
                }
                if (m_movementHeading != value)
                {
                    m_movementHeading = value;
                }
            }
        }

        private void SendForcedMovePacket()
        {
            m_owner.SendPacketNearbyObjects(new SP_Move(Player), true);
            m_sendMovePacket = false;
        }

        public override void StopMove()
        {
            m_started = false;
            PlayerMoveTaskManager.Instance.Remove(Player);
            base.StopMove();
            SetAndSendStopMove();
        }

        public void UpdateFalling(float newZ)
        {
            if (m_lastFallZ != 0)
            {
                m_fallDistance += m_lastFallZ - newZ;
                if (m_fallDistance >= 200)
                {
                    AttackCalculator.CalculateFallDamage(Player, m_fallDistance, false);
                }
            }
            m_lastFallZ = newZ;
            m_owner.ObserverController.NotifyMoveObservers();
        }

        public void StopFalling()
        {
            if (m_lastFallZ != 0)
            {
                if (!Player.IsInState(CreatureState.Flying))
                {
                    AttackCalculator.CalculateFallDamage(Player, m_fallDistance, true);
                }
                m_fallDistance = 0;
                m_lastFallZ = 0;
                m_owner.ObserverController.NotifyMoveObservers();
            }
        }
        public void StartFly()
        {
            Player.SetState(CreatureState.Flying);

            if (Player.PlayerController.OnRide)
                Player.SetState(CreatureState.FloatingCorpse);

            Player.SetFlyState(PlayerFlyState.Flying);
            Player.PlayerStats.TriggerFlyPointReduce();

            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Emote_Start2), true);

            Player.SendPacket(new SP_PlayerStats());

            Player.PlayerController.UpdateReviveState();
        }
        public void StartBoostFly(MotionType emotion = MotionType.None)
        {
            Player.SetFlyState(PlayerFlyState.BoostFly);
            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.StartFlyBoostSpeed, emotion), true);
            //Update Speed calc
        }
        public void StartAirlineFly(int flightPathGroupId)
        {
            Player.SetState(CreatureState.Flying);
            Player.UnSetState(CreatureState.Active);
            m_airlineFlyPath = new AirlineFlyPath(flightPathGroupId);
            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Airline_Start, flightPathGroupId), true);
        }
        public void StopBoostFly()
        {
            Player.SetFlyState(PlayerFlyState.Flying);
            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.StopFlyBoostSpeed), true);
            //Update Speed calc
        }
        public bool SwitchToGliding()
        {
            if (!Player.IsInState(CreatureState.Gliding))
            {
                Player.SetState(CreatureState.Gliding);
                if (Player.FlyState == PlayerFlyState.Regular)
                {
                    Player.PlayerStats.TriggerFlyPointReduce();
                }
                Player.SetFlyState(PlayerFlyState.Gliding);

                m_owner.ObserverController.AddObserver(m_glideObserver);

                Player.SendPacket(new SP_PlayerStats());
                Player.PlayerController.UpdateReviveState();

                return true;
            }
            return false;
        }
        public void StopGliding(bool removeWings = false)
        {
            if (Player.IsInState(CreatureState.Gliding))
            {
                Player.UnSetState(CreatureState.Gliding);
                if (Player.IsInState(CreatureState.Flying))
                {
                    Player.SetFlyState(PlayerFlyState.Flying);
                }
                else
                {
                    Player.SetFlyState(PlayerFlyState.Regular);
                    Player.PlayerStats.TriggerFlyPointRestore();
                    if (removeWings)
                    {
                        Player.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Land));
                    }
                }
                m_owner.ObserverController.RemoveObserver(m_glideObserver);

                Player.SendPacket(new SP_PlayerStats());
                Player.PlayerController.UpdateReviveState();
            }
        }

        public void EndFly(bool forceEndFly = false, bool safeMod = true)
        {
            if (Player.IsInState(CreatureState.Flying) || Player.IsInState(CreatureState.Gliding))
            {
                Player.UnSetState(CreatureState.Flying);
                if (safeMod)
                {
                    Player.SetState(CreatureState.Gliding);
                    if (Player.FlyState == PlayerFlyState.Regular)
                    {
                        Player.PlayerStats.TriggerFlyPointReduce();
                    }
                    Player.SetFlyState(PlayerFlyState.Gliding);

                    m_owner.ObserverController.AddObserver(m_glideObserver);

                    m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.StartGlide), true);

                    if (forceEndFly)//TODO Check
                        m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Land), true);
                }
                else
                {
                    Player.UnSetState(CreatureState.Gliding);
                    Player.UnSetState(CreatureState.FloatingCorpse);
                    Player.SetFlyState(PlayerFlyState.Regular);

                    m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Emote_Start2), true);

                    if (forceEndFly)
                        m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Land), true);

                    m_owner.ObserverController.RemoveObserver(m_glideObserver);
                }
                Player.SendPacket(new SP_PlayerStats());
                Player.PlayerStats.TriggerFlyPointRestore();

                Player.PlayerController.UpdateReviveState();
            }
        }
        #endregion

    }
}
