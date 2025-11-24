using AiCore;
using AiCore.Enums;
using AiCore.Templates;
using AiCore.Templates.Enums;
using GameWorldServer.Model.Ai.Enums;
using GameWorldServer.Model.Ai.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.Ai.Npc
{
    public class NpcAi : ANpcAi
    {
        #region Variables
        protected GameNpcAiPattern m_aiPattern;

        NpcGeneralAi m_parent;

        public override AttackIntention AttackIntention => m_parent.AttackIntention;
        #endregion
        public NpcAi([NotNull] GameNpcAiPattern aiPattern) : base()
        {
            m_aiPattern = aiPattern;
            m_parent = new NpcGeneralAi(this);
        }
        internal override void SetOwner([NotNull] ACreatureObject creature)
        {
            base.SetOwner(creature);
            m_parent.SetOwner(creature);
        }
        public override void DoNextAction()
        {
            base.DoNextAction();
        }
        public bool AddPatterns(ICollection<EventPattern> patterns, AiEnv env)
        {
            AiAction aiAction;
            foreach (var pattern in patterns)
            {
                if (pattern.Validation(this, env))//Ha aktivál egy skillt és utána jön még egy akkor a cast time-ot megg kell várni,
                    //Valamitn alkalmazkodni kell a target elvesztésével kapcsolatban (cast megszakítás stb.) TODO Ai fontos!!!
                {
                    switch (pattern.ActionCategory)
                    {
                        case EventActionCategory.Planned:

                            foreach (var action in pattern.Actions)
                            {
                                aiAction = new AiAction();
                                aiAction.MainAction = a => action.DoAction(a, this, env, aiAction);
                                aiAction.BreakAction = a => action.DoBreakAction(a, this, env, aiAction);
                                AddAction(aiAction, pattern.ActionCategory);
                            }
                            return true;
                        case EventActionCategory.Direct:
                        case EventActionCategory.Instant:
                            for (int i = pattern.Actions.Count - 1; i >= 0; i--)
                            {
                                aiAction = new AiAction();
                                aiAction.MainAction = a => pattern.Actions[i].DoAction(a, this, env, aiAction);
                                aiAction.BreakAction = a => pattern.Actions[i].DoBreakAction(a, this, env, aiAction);
                                AddAction(aiAction, pattern.ActionCategory);
                            }
                            return true;
                        default:
                            return false;
                    }
                }
            }
            return false;
        }
        
        #region AiPattern events
        protected override void OnSeeUserEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeUserEvent ?? null, this, env))
                m_parent.OnUserEvent(CreatureAiUserEvent.SeeUser, env, false);
        }
        protected override void OnEnterAttackStateEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnEnterAttackStateEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.EnterAttackState, env, false);
        }
        protected override void OnBattleTimerEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnBattleTimerEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.BattleTimer, env, false);
        }
        protected override void OnWakeUpEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnWakeUpEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.WakeUp, AiEnv.Default(m_owner), false);
        }
        protected override void OnArrivedAtWaypointEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnArrivedAtWaypointEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.ArrivedAtWaypoint, AiEnv.Default(m_owner), false);
        }
        protected override void OnDieEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnDieEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.Die, AiEnv.Default(m_owner), false);
        }
        protected override void OnMessageEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnMessageEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.Message, env, false);
        }
        protected override void OnAttackedEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnAttackedEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.Attacked, env, false);
        }
        protected override void OnSpelledEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSpelledEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.Spelled, env, false);
        }
        protected override void OnSeeFriendAttackedEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeFriendAttackedEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.SeeFriendAttacked, env, false);
        }
        protected override void OnFriendSpelledEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnFriendSpelledEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.FriendSpelled, env, false);
        }
        protected override void OnLeaveAttackStateEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnLeaveAttackStateEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.LeaveAttackState, AiEnv.Default(m_owner), false);
        }
        protected override void OnKilledByUserEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnKilledByUserEvent ?? null, this, env))
                m_parent.OnUserEvent(CreatureAiUserEvent.KilledByUser, env, false);
        }
        protected override void OnEnterAbnormalStateEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnEnterAbnormalStateEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.EnterAbnormalState, env, false);
        }
        protected override void OnSenseFriendKilledByUserEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSenseFriendKilledByUserEvent ?? null, this, env))
                m_parent.OnUserEvent(CreatureAiUserEvent.SenseFriendKilledByUser, env, false);
        }
        protected override void OnKilledByNpcEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnKilledByNpcEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.KilledByNpc, env, false);
        }
        protected override void OnStopToFleeEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnStopToFleeEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.StopToFlee, AiEnv.Default(m_owner), false);
        }
        protected override void OnSeeUserMoveEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeUserMoveEvent ?? null, this, env))
                m_parent.OnUserEvent(CreatureAiUserEvent.SeeUserMove, env, false);
        }
        protected override void OnIdleTimerEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnIdleTimerEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.IdleTimer, env, false);
        }
        protected override void OnEnterIdleStateEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnEnterIdleStateEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.EnterIdleState, AiEnv.Default(m_owner), false);
        }
        protected override void OnSpawnEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnDespawnEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.Spawn, AiEnv.Default(m_owner), false);
        }
        protected override void OnDespawnEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnDespawnEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.Despawn, AiEnv.Default(m_owner), false);
        }
        protected override void OnSeeNpcEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeNpcEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.SeeNpc, env, false);
        }
        protected override void OnSeeFriendAttackingEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeFriendAttackingEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.SeeFriendAttacking, env, false);
        }
        protected override void OnFriendSpellingEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnFriendSpellingEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.FriendSpelling, env, false);
        }
        protected override void OnStopToRandomMoveEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnStopToRandomMoveEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.StopToRandomMove, AiEnv.Default(m_owner), false);
        }
        protected override void OnTalkedByUserEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnTalkedByUserEvent ?? null, this, env))
                m_parent.OnUserEvent(CreatureAiUserEvent.TalkedByUser, env, false);
        }
        protected override void OnMostHatingUpdatedEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnMostHatingUpdatedEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.MostHatingUpdated, AiEnv.Default(m_owner), false);
        }
        protected override void OnSeeNpcMoveEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeNpcMoveEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.SeeNpcMove, env, false);
        }
        protected override void OnSeeFriendKilledByUserEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeFriendKilledByUserEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnUserEvent(CreatureAiUserEvent.SeeFriendKilledByUser, env, false);
        }
        protected override void OnSeeSpellEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeSpellEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.SeeSpell, env, false);
        }
        protected override void OnLeaveAbnormalStateEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnLeaveAbnormalStateEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.LeaveAbnormalState, env, false);
        }
        protected override void OnDamagedEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnDamagedEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.Damaged, AiEnv.Default(m_owner), false);
        }
        protected override void OnFriendEnterAttackStateEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnFriendEnterAttackStateEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.FriendEnterAttackState, env, false);
        }
        protected override void OnCastedEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnCastedEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.Casted, env, false);
        }
        protected override void OnArrivedAtPointEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnArrivedAtPointEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.ArrivedAtPoint, AiEnv.Default(m_owner), false);
        }
        protected override void OnEnterReturnSpEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnEnterReturnSpEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.EnterReturnSp, AiEnv.Default(m_owner), false);
        }
        protected override void OnLeaveReturnSpEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnLeaveReturnSpEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.LeaveReturnSp, AiEnv.Default(m_owner), false);
        }
        protected override void OnHyperlinkClickedEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnHyperlinkClickedEvent ?? null, this, env))
                m_parent.OnUserEvent(CreatureAiUserEvent.HyperlinkClicked, env, false);
        }
        protected override void OnQuestFinishedEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnQuestFinishedEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.QuestFinished, AiEnv.Default(m_owner), false);
        }
        protected override void OnUserEnterSensoryAreaEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnUserEnterSensoryAreaEvent ?? null, this, env))
                m_parent.OnUserEvent(CreatureAiUserEvent.UserEnterSensoryArea, env, false);
        }
        protected override void OnUserLeaveSensoryAreaEvent(AiEnv env)
        {
            //TODO
        }
        protected override void OnSeeAttackedEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeAttackedEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.SeeAttacked, env, false);
        }
        protected override void OnSeeMasterSpelledEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnSeeMasterSpelledEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.SeeMasterSpelled, env, false);
        }
        protected override void OnHealedByUserEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnHealedByUserEvent ?? null, this, env))
                m_parent.OnUserEvent(CreatureAiUserEvent.HealedByUser, env, false);
        }
        protected override void OnLeaveWakeupStateEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnLeaveWakeupStateEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.LeaveWakeupState, AiEnv.Default(m_owner), false);
        }
        protected override void OnEnterWakeupStateEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnEnterWakeupStateEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.EnterWakeupState, AiEnv.Default(m_owner), false);
        }
        protected override void OnPartyMbrAttackingEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnPartyMbrAttackingEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.PartyMbrAttacking, env, false);
        }
        protected override void OnPartyMbrAttackedEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnPartyMbrAttackedEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.PartyMbrAttacked, env, false);
        }
        protected override void OnPartyMbrSpelledEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnPartyMbrSpelledEvent ?? null, this, env))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.PartyMbrSpelled, env, false);
        }
        protected override void OnPartyMbrEnterAttackStateEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnPartyMbrEnterAttackStateEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.PartyMbrEnterAttackState, env, false);
        }
        protected override void OnGaugeBeginEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnGaugeBeginEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.GaugeBegin, AiEnv.Default(m_owner), false);
        }
        protected override void OnGaugeStopEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnGaugeStopEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.GaugeStop, AiEnv.Default(m_owner), false);
        }
        protected override void OnGaugeEndEvent()
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnGaugeEndEvent ?? null, this, AiEnv.Default(m_owner)))
                m_parent.OnGeneralEvent(CreatureAiGeneralEvent.GaugeEnd, AiEnv.Default(m_owner), false);
        }
        protected override void OnMasterAttackedEvent(AiEnv env)
        {
            if (!m_aiPattern.OnEvent(m_aiPattern?.EventHandlers.OnMasterAttackedEvent ?? null, this, env))
                m_parent.OnCreatureEvent(CreatureAiEvent.MasterAttacked, env, false);
        }

        protected override void OnMoveValidate()
        {
            m_parent.OnGeneralEvent(CreatureAiGeneralEvent.MoveValidate, AiEnv.Default(m_owner), false);
        }

        protected override void OnLeaveTalkedByUserEvent(AiEnv env)
        {

        }
        #endregion
    }
}
