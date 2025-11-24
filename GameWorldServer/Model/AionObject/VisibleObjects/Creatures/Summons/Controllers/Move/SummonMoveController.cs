using Common.Helpers;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using MathCore;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers.Move
{
    public class SummonMoveController : ACreatureMoveController
    {
        #region Variables
        protected bool m_sendMovePacket;
        #endregion        
        #region Properties
        public SummonObject Summon => (SummonObject)m_owner;
        public override float MovementSpeed => base.MovementSpeed;
        #endregion
        public SummonMoveController()
        {
            m_sendMovePacket = true;
        }
        #region Events
        public override void OnDepatureMove()
        {
            InMove = true;
            PlayerMoveTaskManager.Instance.Add(Summon);
            //TODO cancel skill and item
            base.OnDepatureMove();
        }

        public override void OnMove()
        {
            m_owner.ObserverController.NotifyMoveObservers();
            base.OnMove();
        }
        public override void OnStopMove()
        {
            PlayerMoveTaskManager.Instance.Remove(Summon);
            m_owner.ObserverController.NotifyMoveObservers();
            InMove = false;
            base.OnStopMove();
        }
        #endregion
        #region Actions
        public override void StartMovingToDestination()
        {
            UpdateLastMove();
            if (Summon.EffectController.IsAbnormalState(AbnormalState.Fear) && !m_started)
            {
                m_started = true;
                m_movementMask = MovementMask.NpcStartMove;
                SendForcedMovePacket();
                PlayerMoveTaskManager.Instance.Add(Summon);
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
            float currentSpeed = Summon.MoveController.MovementSpeed;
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
            m_owner.SendPacketNearbyObjects(new SP_Move(Summon), true);
            m_sendMovePacket = false;
        }

        public override void StopMove()
        {
            m_started = false;
            PlayerMoveTaskManager.Instance.Remove(Summon);
            base.StopMove();
            SetAndSendStopMove();
        }
        #endregion
    }
}
