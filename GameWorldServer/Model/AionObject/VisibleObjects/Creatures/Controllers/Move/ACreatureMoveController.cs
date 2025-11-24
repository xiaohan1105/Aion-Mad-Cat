using AiCore.Enums;
using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;
using GameWorldServer.Network.Aion.Server;
using MathCore;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move
{
    public abstract class ACreatureMoveController : VisibleObjectMoveController
    {
        #region Variables
        protected MovementMask m_movementMask;
        protected int m_unk1, m_unk2;
        protected short m_movementHeading;
        protected bool m_started = false;
        protected long m_lastMoveUpdate;
        protected SimpleTask m_idleTimer;
        protected ACreatureAi m_creatureAi;
        #endregion
        #region Properties
        public ACreatureObject CreatureOwner => m_owner as ACreatureObject;
        public MovementMask MovementMask { get =>  m_movementMask; set => m_movementMask = value; }
        public short MovementHeading => m_movementHeading;
        public int Unk1 { get => m_unk1; set => m_unk1 = value; }
        public int Unk2 { get => m_unk2; set => m_unk2 = value; }
        public bool InMove { get; set; }
        public long LastMoveUpdate => m_lastMoveUpdate;
        public virtual float MovementSpeed
        {
            get
            {
                return (float)(CreatureOwner.CreatureStats.Speed.Value / 1000f);
            }
        }
        public bool IsIdleTimer => m_idleTimer?.Activated ?? false;
        #endregion

        internal override void SetOwner([NotNull] VisibleObject creature)
        {
            if (creature is ACreatureObject)
            {
                base.SetOwner(creature);
                m_creatureAi = CreatureOwner.CreatureController.CreatureAi;
            }
        }
        #region Events
        public virtual void OnMove()
        {
            AiNotifyService.OnMove(m_creatureAi);
            //TODO Update Zones
        }
        public virtual void OnDepatureMove()
        {
            m_owner.ObserverController.NotifyMoveObservers();

            m_creatureAi.SetState(CreatureAiState.Walking);
            AiNotifyService.OnMove(m_creatureAi);
        }
        public virtual void OnArrivalMove()
        {
            m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.ArrivedAtPoint, AiEnv.Default(CreatureOwner));
            OnStopToFlee();
        }
        public virtual void OnStopMove()
        {
            m_creatureAi.UnSetState(CreatureAiState.Walking);
            m_creatureAi.UnSetState(CreatureAiState.GotoWayPoint);
            m_creatureAi.UnSetState(CreatureAiState.GotoPoint);

            m_creatureAi.SetState(CreatureAiState.Idle);

            m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.EnterIdleState, AiEnv.Default(CreatureOwner));
        }
        public virtual void OnForcedMove(ACreatureObject forcer, Vector3F location, byte moveType = 0)
        {
            m_owner.SendPacketNearbyObjects(new SP_ForcedMove(forcer, CreatureOwner, location, moveType), true);
        }
        public virtual void OnStopToFlee()
        {
            if (m_creatureAi.IsInState(CreatureAiState.Flee))
            {
                m_creatureAi.UnSetState(CreatureAiState.Flee);
                m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.StopToFlee, AiEnv.Default(CreatureOwner));
            }
        }
        #endregion
        #region Actions
        public void UpdateLastMove()
        {
            m_lastMoveUpdate = Utility.CurrentUnixMillisec;
        }
        public virtual void StopMove()
        {
            m_targetDest = Vector3F.Zero;
        }
        public virtual void StayIdle(int delay, MovementMask forceMovementMask = MovementMask.None)
        {
            OnStopMove();

            m_idleTimer?.Deactivate();
            m_idleTimer = null;
            if (delay > 0)
            {
                m_idleTimer = ThreadPoolManager.Schedule($"IdleTimer_{delay}_{m_owner.ObjectId}", () =>
                {
                    m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.IdleTimer, AiEnv.OnIdleTimerEvent(CreatureOwner, forceMovementMask));
                }, delay);
            }
        }
        protected void SetAndSendStopMove()
        {
            m_movementMask = MovementMask.Immediate;
            m_owner.SendPacketNearbyObjects(new SP_Move(CreatureOwner));
        }
        #endregion
        public virtual bool IsDestinationArrived() => true;
    }
}
