using AiCore.Enums;
using AiCore.Templates.Enums;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai.Attributes;
using GameWorldServer.Model.Ai.Enums;
using GameWorldServer.Model.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;

namespace GameWorldServer.Model.Ai.Npc
{
    [AiName("npc")]
    public class NpcGeneralAi : ANpcAi
    {
        #region Varibales
        protected ANpcAi m_childAi;
        #endregion
        #region Properties
        public override AttackIntention AttackIntention
        {
            get
            {
                if (m_owner.AttackController.MostHated == null || m_owner.AttackController.MostHated.CreatureStats.AlreadyDespawn)
                    return AttackIntention.FinishAttack;
                if (m_owner.Target == null || m_owner.Target != m_owner.AttackController.MostHated)
                {
                    m_owner.Controller.ChangeTarget(m_owner.AttackController.MostHated);
                    return AttackIntention.SwitchTarget;
                }
                return AttackIntention.SimpleAttack;

            }
        }
        protected ANpcAi MainAi => m_childAi != null ? m_childAi : this;
        #endregion
        public NpcGeneralAi()//must empty constructor because need to AiName attribute
        {
            m_childAi = null;
        }
        public NpcGeneralAi(ANpcAi childAi)
        {
            m_childAi = childAi;
        }
        public override bool IsInState(CreatureAiState state)
        {
            return m_childAi?.IsInState(state) ?? base.IsInState(state);
        }
        public override bool SetState(CreatureAiState state)
        {
            return m_childAi?.SetState(state) ?? base.SetState(state);
        }

        public override void UnSetState(CreatureAiState state)
        {
            if (m_childAi == null)
                base.UnSetState(state);
            else
                m_childAi?.UnSetState(state);
        }
        #region Events
        protected override void OnMoveValidate()
        {
            Owner.MoveController.OnMove();
            if (IsInState(CreatureAiState.Attack))
            {
                if (GameMathHelper.IsInAttackRange(m_owner, m_owner.CreatureTarget))
                {
                    NpcOwner.NpcMoveController.OnSuccessMove();
                    AddAction(a =>
                    {
                        AiWalkService.StopWalking(MainAi);
                        AiAttackService.AttackAction(MainAi);
                        a.Status = AiActionStatus.Success;
                    }, EventActionCategory.Planned);
                    return;
                }
                if (AiAttackService.CheckGiveupDistance(MainAi))
                {
                    AddAction(a =>
                    {
                        AiAttackService.GiveupAttack(MainAi);
                    }, EventActionCategory.Direct);
                    return;
                }
            }
            else
            {
                AiAttackService.CheckAggro(MainAi);
            }
        }

        protected override void OnSeeUserEvent(AiEnv env)
        {
            if (!IsInState(CreatureAiState.Attack) && AiAttackService.CheckAggro(MainAi, env.Seen))
            {
                AiAttackService.StartAttack(MainAi, env.Seen);
            }
        }

        protected override void OnWakeUpEvent()
        {
            if (AiWalkService.HasWalkRoutes(MainAi))
            {
                MoveType = MoveType;
                AiWalkService.StartWalking(MainAi, 0);
            }
        }

        protected override void OnArrivedAtWaypointEvent()
        {
            AiWalkService.GotoNextWayPoint(MainAi);
        }

        protected override void OnSeeUserMoveEvent(AiEnv env)
        {
            if (!IsInState(CreatureAiState.Attack) && AiAttackService.CheckAggro(MainAi, env.Seen))
            {
                AiAttackService.StartAttack(MainAi, env.Seen);
            }
        }

        protected override void OnSeeNpcEvent(AiEnv env)
        {
            if (!IsInState(CreatureAiState.Attack) && AiAttackService.CheckAggro(MainAi, env.Seen))
            {
                AiAttackService.StartAttack(MainAi, env.Seen);
            }
        }

        protected override void OnTalkedByUserEvent(AiEnv env)
        {
            AddAction(a =>
            {
                MoveType = MoveType.MovetypeNotSpecified;
                Owner.CreatureController.CreatureMoveController.StopMove();
            }, EventActionCategory.Direct);
        }

        protected override void OnLeaveTalkedByUserEvent(AiEnv env)
        {
            if (AiWalkService.HasWalkRoutes(MainAi))
            {
                AiWalkService.GotoNextWayPoint(MainAi);
            }
        }

        protected override void OnSeeNpcMoveEvent(AiEnv env)
        {
            if (!IsInState(CreatureAiState.Attack) && AiAttackService.CheckAggro(MainAi, env.Seen))
            {
                AiAttackService.StartAttack(MainAi, env.Seen);
            }
        }
        protected override void OnArrivedAtPointEvent()
        {
            Owner.MoveController.OnMove();
            //if (IsInState(CreatureAiState.Attack))
            //{
            //    AddAction(a =>
            //    {
            //        AiAttackService.AttackAction(this);
            //    }, EventActionCategory.Planned);
            //}
        }
        protected override void OnUserEnterSensoryAreaEvent(AiEnv env)
        {
            if (!IsInState(CreatureAiState.Attack) && AiAttackService.CheckAggro(MainAi, env.EventTarget))
            {
                AiAttackService.StartAttack(MainAi, env.Seen);
            }
        }
        #endregion
    }
}
