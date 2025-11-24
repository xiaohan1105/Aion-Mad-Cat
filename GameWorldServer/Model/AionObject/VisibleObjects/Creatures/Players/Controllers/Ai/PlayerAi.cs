using AiCore.Enums;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Ai
{
    public class PlayerAi : ACreatureAi
    {
        #region Properties
        public PlayerObject PlayerOwner => (PlayerObject)m_owner;
        #endregion
        public PlayerAi()
        {
            SetState(CreatureAiState.WakeUp);
        }
        protected override void OnMoveValidate()
        {

        }
        protected override void OnArrivedAtPointEvent()
        {

        }

        protected override void OnArrivedAtWaypointEvent()
        {

        }

        protected override void OnAttackedEvent(AiEnv env)
        {

        }

        protected override void OnBattleTimerEvent(AiEnv env)
        {

        }

        protected override void OnCastedEvent(AiEnv env)
        {

        }

        protected override void OnDamagedEvent()
        {

        }

        protected override void OnSpawnEvent()
        {

        }

        protected override void OnDespawnEvent()
        {

        }

        protected override void OnDieEvent()
        {

        }

        protected override void OnEnterAbnormalStateEvent(AiEnv env)
        {

        }

        protected override void OnEnterAttackStateEvent(AiEnv env)
        {

        }

        protected override void OnEnterIdleStateEvent()
        {

        }

        protected override void OnEnterReturnSpEvent()
        {

        }

        protected override void OnEnterWakeupStateEvent()
        {

        }

        protected override void OnFriendEnterAttackStateEvent(AiEnv env)
        {

        }

        protected override void OnFriendSpelledEvent(AiEnv env)
        {

        }

        protected override void OnFriendSpellingEvent(AiEnv env)
        {

        }

        protected override void OnGaugeBeginEvent()
        {

        }

        protected override void OnGaugeEndEvent()
        {

        }

        protected override void OnGaugeStopEvent()
        {

        }

        protected override void OnHealedByUserEvent(AiEnv env)
        {

        }

        protected override void OnHyperlinkClickedEvent(AiEnv env)
        {

        }

        protected override void OnIdleTimerEvent(AiEnv env)
        {

        }

        protected override void OnKilledByNpcEvent(AiEnv env)
        {

        }

        protected override void OnKilledByUserEvent(AiEnv env)
        {

        }

        protected override void OnLeaveAbnormalStateEvent(AiEnv env)
        {

        }

        protected override void OnLeaveAttackStateEvent()
        {

        }

        protected override void OnLeaveReturnSpEvent()
        {

        }

        protected override void OnLeaveWakeupStateEvent()
        {

        }

        protected override void OnMasterAttackedEvent(AiEnv env)
        {

        }

        protected override void OnMessageEvent(AiEnv env)
        {

        }

        protected override void OnMostHatingUpdatedEvent()
        {

        }

        protected override void OnPartyMbrAttackedEvent(AiEnv env)
        {

        }

        protected override void OnPartyMbrAttackingEvent(AiEnv env)
        {

        }

        protected override void OnPartyMbrEnterAttackStateEvent(AiEnv env)
        {

        }

        protected override void OnPartyMbrSpelledEvent(AiEnv env)
        {

        }

        protected override void OnQuestFinishedEvent()
        {

        }

        protected override void OnSeeAttackedEvent(AiEnv env)
        {

        }

        protected override void OnSeeFriendAttackedEvent(AiEnv env)
        {

        }

        protected override void OnSeeFriendAttackingEvent(AiEnv env)
        {

        }

        protected override void OnSeeFriendKilledByUserEvent(AiEnv env)
        {

        }

        protected override void OnSeeMasterSpelledEvent(AiEnv env)
        {

        }

        protected override void OnSeeNpcEvent(AiEnv env)
        {

        }

        protected override void OnSeeNpcMoveEvent(AiEnv env)
        {

        }

        protected override void OnSeeSpellEvent(AiEnv env)
        {

        }

        protected override void OnSeeUserEvent(AiEnv env)
        {

        }

        protected override void OnSeeUserMoveEvent(AiEnv env)
        {

        }

        protected override void OnSenseFriendKilledByUserEvent(AiEnv env)
        {

        }

        protected override void OnSpelledEvent(AiEnv env)
        {

        }

        protected override void OnStopToFleeEvent()
        {

        }

        protected override void OnStopToRandomMoveEvent()
        {

        }

        protected override void OnTalkedByUserEvent(AiEnv env)
        {

        }

        protected override void OnLeaveTalkedByUserEvent(AiEnv env)
        {

        }

        protected override void OnUserEnterSensoryAreaEvent(AiEnv env)
        {

        }

        protected override void OnUserLeaveSensoryAreaEvent(AiEnv env)
        {

        }

        protected override void OnWakeUpEvent()
        {

        }
    }
}
