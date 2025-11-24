using AiCore;
using AiCore.Enums;
using AiCore.Templates.Enums;
using Common.Utilities;
using GameWorldServer.Model.Ai;
using MathCore;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai
{
    public abstract class ACreatureAi
    {
        #region Variables
        protected ACreatureObject m_owner;
        protected CreatureAiState m_state;
        #endregion
        #region Properties
        public ACreatureObject Owner => m_owner;
        #endregion
        protected ACreatureAi()
        {
            
        }
        internal virtual void SetOwner([NotNull] ACreatureObject creature)
        {
            if (m_owner == null) m_owner = creature;
        }
        public virtual bool IsInState(CreatureAiState state)
        {
            return m_state.HasFlag(state);
        }
        public virtual bool SetState(CreatureAiState state)
        {
            if (IsInState(state)) return false;
            m_state |= state;
            return true;
        }
        public virtual void UnSetState(CreatureAiState state)
        {
            m_state &= ~state;
        }
        public void OnGeneralEvent(CreatureAiGeneralEvent aiEvent, AiEnv env, bool logging = true)
        {
            if (!m_owner.WorldPosition.LevelRegion.IsActive) return;
            if (logging) Log.Ai($"General Event: {aiEvent}, {env.Owner}");
            switch (aiEvent)
            {
                case CreatureAiGeneralEvent.Spelled:
                    OnSpelledEvent(env);
                    break;
                case CreatureAiGeneralEvent.FriendSpelled:
                    OnFriendSpelledEvent(env);
                    break;
                case CreatureAiGeneralEvent.FriendSpelling:
                    OnFriendSpellingEvent(env);
                    break;
                case CreatureAiGeneralEvent.PartyMbrSpelled:
                    OnPartyMbrSpelledEvent(env);
                    break;
                case CreatureAiGeneralEvent.SeeSpell:
                    OnSeeSpellEvent(env);
                    break;
                case CreatureAiGeneralEvent.SeeMasterSpelled:
                    OnSeeMasterSpelledEvent(env);
                    break;
                case CreatureAiGeneralEvent.EnterAttackState:
                    OnEnterAttackStateEvent(env);
                    break;
                case CreatureAiGeneralEvent.WakeUp:
                    OnWakeUpEvent();
                    break;
                case CreatureAiGeneralEvent.MoveValidate:
                    OnMoveValidate();
                    break;
                case CreatureAiGeneralEvent.ArrivedAtWaypoint:
                    OnArrivedAtWaypointEvent();
                    break;
                case CreatureAiGeneralEvent.Die:
                    OnDieEvent();
                    break;
                case CreatureAiGeneralEvent.Message:
                    OnMessageEvent(env);
                    break;
                case CreatureAiGeneralEvent.LeaveAttackState:
                    OnLeaveAttackStateEvent();
                    break;
                case CreatureAiGeneralEvent.EnterAbnormalState:
                    OnEnterAbnormalStateEvent(env);
                    break;
                case CreatureAiGeneralEvent.StopToFlee:
                    OnStopToFleeEvent();
                    break;
                case CreatureAiGeneralEvent.BattleTimer:
                    OnBattleTimerEvent(env);
                    break;
                case CreatureAiGeneralEvent.IdleTimer:
                    OnIdleTimerEvent(env);
                    break;
                case CreatureAiGeneralEvent.EnterIdleState:
                    OnEnterIdleStateEvent();
                    break;
                case CreatureAiGeneralEvent.Spawn:
                    OnSpawnEvent();
                    break;
                case CreatureAiGeneralEvent.Despawn:
                    OnDespawnEvent();
                    break;
                case CreatureAiGeneralEvent.StopToRandomMove:
                    OnStopToRandomMoveEvent();
                    break;
                case CreatureAiGeneralEvent.MostHatingUpdated:
                    OnMostHatingUpdatedEvent();
                    break;
                case CreatureAiGeneralEvent.LeaveAbnormalState:
                    OnLeaveAbnormalStateEvent(env);
                    break;
                case CreatureAiGeneralEvent.Damaged:
                    OnDamagedEvent();
                    break;
                case CreatureAiGeneralEvent.Casted:
                    OnCastedEvent(env);
                    break;
                case CreatureAiGeneralEvent.ArrivedAtPoint:
                    OnArrivedAtPointEvent();
                    break;
                case CreatureAiGeneralEvent.EnterReturnSp:
                    OnEnterReturnSpEvent();
                    break;
                case CreatureAiGeneralEvent.LeaveReturnSp:
                    OnLeaveReturnSpEvent();
                    break;
                case CreatureAiGeneralEvent.QuestFinished:
                    OnQuestFinishedEvent();
                    break;
                case CreatureAiGeneralEvent.LeaveWakeupState:
                    OnLeaveWakeupStateEvent();
                    break;
                case CreatureAiGeneralEvent.EnterWakeupState:
                    OnEnterWakeupStateEvent();
                    break;
                case CreatureAiGeneralEvent.GaugeBegin:
                    OnGaugeBeginEvent();
                    break;
                case CreatureAiGeneralEvent.GaugeStop:
                    OnGaugeStopEvent();
                    break;
                case CreatureAiGeneralEvent.GaugeEnd:
                    OnGaugeEndEvent();
                    break;
            }
        }
        public void OnUserEvent(CreatureAiUserEvent aiEvent, AiEnv env, bool logging = true)
        {
            if (!m_owner.WorldPosition.LevelRegion.IsActive) return;
            if (logging) Log.Ai($"User Event: {aiEvent}, {env.Owner}");
            switch (aiEvent)
            {
                case CreatureAiUserEvent.SeeUser:
                    OnSeeUserEvent(env);
                    break;
                case CreatureAiUserEvent.KilledByUser:
                    OnKilledByUserEvent(env);
                    break;
                case CreatureAiUserEvent.SenseFriendKilledByUser:
                    OnSenseFriendKilledByUserEvent(env);
                    break;
                case CreatureAiUserEvent.SeeUserMove:
                    OnSeeUserMoveEvent(env);
                    break;
                case CreatureAiUserEvent.TalkedByUser:
                    OnTalkedByUserEvent(env);
                    break;
                case CreatureAiUserEvent.HyperlinkClicked:
                    OnHyperlinkClickedEvent(env);
                    break;
                case CreatureAiUserEvent.LeaveTalkedByUser:
                    OnLeaveTalkedByUserEvent(env);
                    break;
                case CreatureAiUserEvent.SeeFriendKilledByUser:
                    OnSeeFriendKilledByUserEvent(env);
                    break;
                case CreatureAiUserEvent.HealedByUser:
                    OnHealedByUserEvent(env);
                    break;
                case CreatureAiUserEvent.UserEnterSensoryArea:
                    OnUserEnterSensoryAreaEvent(env);
                    break;
                case CreatureAiUserEvent.UserLeaveSensoryArea:
                    OnUserLeaveSensoryAreaEvent(env);
                    break;
            }
        }
        public void OnCreatureEvent(CreatureAiEvent aiEvent, AiEnv env, bool logging = true)
        {
            if (!m_owner.WorldPosition.LevelRegion.IsActive) return;
            if (logging) Log.Ai($"Creature Event: {aiEvent}, {env.Owner}");
            switch (aiEvent)
            {
                case CreatureAiEvent.Attacked:
                    OnAttackedEvent(env);
                    break;
                case CreatureAiEvent.SeeFriendAttacked:
                    OnSeeFriendAttackedEvent(env);
                    break;
                case CreatureAiEvent.KilledByNpc:
                    OnKilledByNpcEvent(env);
                    break;
                case CreatureAiEvent.SeeNpc:
                    OnSeeNpcEvent(env);
                    break;
                case CreatureAiEvent.SeeFriendAttacking:
                    OnSeeFriendAttackingEvent(env);
                    break;
                case CreatureAiEvent.SeeNpcMove:
                    OnSeeNpcMoveEvent(env);
                    break;
                case CreatureAiEvent.FriendEnterAttackState:
                    OnFriendEnterAttackStateEvent(env);
                    break;
                case CreatureAiEvent.SeeAttacked:
                    OnSeeAttackedEvent(env);
                    break;
                case CreatureAiEvent.PartyMbrAttacking:
                    OnPartyMbrAttackingEvent(env);
                    break;
                case CreatureAiEvent.PartyMbrAttacked:
                    OnPartyMbrAttackedEvent(env);
                    break;
                case CreatureAiEvent.PartyMbrEnterAttackState:
                    OnPartyMbrEnterAttackStateEvent(env);
                    break;
                case CreatureAiEvent.MasterAttacked:
                    OnMasterAttackedEvent(env);
                    break;
            }
        }
        #region Events
        protected virtual void OnMoveValidate() { }//Fine
        protected virtual void OnSeeUserEvent(AiEnv env) { }//Fine
        protected virtual void OnEnterAttackStateEvent(AiEnv env) { }//Fine
        protected virtual void OnBattleTimerEvent(AiEnv env) { }//Fine
        protected virtual void OnWakeUpEvent() { }//Fine
        protected virtual void OnArrivedAtWaypointEvent() { }//Fine
        protected virtual void OnDieEvent() { }//Fine
        protected virtual void OnMessageEvent(AiEnv env) { }//Fine
        protected virtual void OnAttackedEvent(AiEnv env) { }//Fine
        protected virtual void OnSpelledEvent(AiEnv env) { }//Fine
        protected virtual void OnSeeFriendAttackedEvent(AiEnv env) { }//Fine
        protected virtual void OnFriendSpelledEvent(AiEnv env) { }//Fine
        protected virtual void OnLeaveAttackStateEvent() { }//Fine
        protected virtual void OnKilledByUserEvent(AiEnv env) { }//Fine
        protected virtual void OnEnterAbnormalStateEvent(AiEnv env) { }//Fine
        protected virtual void OnSenseFriendKilledByUserEvent(AiEnv env) { }//TODO
        protected virtual void OnKilledByNpcEvent(AiEnv env) { }//Fine
        protected virtual void OnStopToFleeEvent() { }//Fine
        protected virtual void OnSeeUserMoveEvent(AiEnv env) { }//Fine
        protected virtual void OnIdleTimerEvent(AiEnv env) { }//Fine
        protected virtual void OnEnterIdleStateEvent() { }//Fine
        protected virtual void OnSpawnEvent() { }//Fine
        protected virtual void OnDespawnEvent() { }//Fine
        protected virtual void OnSeeNpcEvent(AiEnv env) { }//Fine
        protected virtual void OnSeeFriendAttackingEvent(AiEnv env) { }//Fine
        protected virtual void OnFriendSpellingEvent(AiEnv env) { }//Fine
        protected virtual void OnStopToRandomMoveEvent() { }//Fine
        protected virtual void OnTalkedByUserEvent(AiEnv env) { }//Fine
        protected virtual void OnLeaveTalkedByUserEvent(AiEnv env) { }//Fine
        protected virtual void OnMostHatingUpdatedEvent() { }//Fine
        protected virtual void OnSeeNpcMoveEvent(AiEnv env) { }//Fine
        protected virtual void OnSeeFriendKilledByUserEvent(AiEnv env) { }//Fine
        protected virtual void OnSeeSpellEvent(AiEnv env) { }//Fine
        protected virtual void OnLeaveAbnormalStateEvent(AiEnv env) { }//Fine
        protected virtual void OnDamagedEvent() { }//Fine
        protected virtual void OnFriendEnterAttackStateEvent(AiEnv env) { }//Fine
        protected virtual void OnCastedEvent(AiEnv env) { }//Fine
        protected virtual void OnArrivedAtPointEvent() { }//Fine
        protected virtual void OnEnterReturnSpEvent() { }//Fine
        protected virtual void OnLeaveReturnSpEvent() { }//Fine
        protected virtual void OnHyperlinkClickedEvent(AiEnv env) { }//Fine
        protected virtual void OnQuestFinishedEvent() { }//TODO
        protected virtual void OnUserEnterSensoryAreaEvent(AiEnv env) { }//Fine
        protected virtual void OnUserLeaveSensoryAreaEvent(AiEnv env) { }//Fine
        protected virtual void OnSeeAttackedEvent(AiEnv env) { }//Fine
        protected virtual void OnSeeMasterSpelledEvent(AiEnv env) { }//Fine
        protected virtual void OnHealedByUserEvent(AiEnv env) { }//Fine
        protected virtual void OnLeaveWakeupStateEvent() { }//Fine
        protected virtual void OnEnterWakeupStateEvent() { }//Fine
        protected virtual void OnPartyMbrAttackingEvent(AiEnv env) { }//Fine
        protected virtual void OnPartyMbrAttackedEvent(AiEnv env) { }//Fine
        protected virtual void OnPartyMbrSpelledEvent(AiEnv env) { }//Fine
        protected virtual void OnPartyMbrEnterAttackStateEvent(AiEnv env) { }//Fine
        protected virtual void OnGaugeBeginEvent() { }//TODO
        protected virtual void OnGaugeStopEvent() { }//TODO
        protected virtual void OnGaugeEndEvent() { }//TODO
        protected virtual void OnMasterAttackedEvent(AiEnv env) { }//Fine
        #endregion
        #region Actions
        public virtual void UseSkill(AiEnv env, TargetIndicator indicator, SkillIndicator skill) { }
        public virtual void DespawnSelf() { }
        public virtual void DoNothing() { }
        public virtual void AddBattleTimer(BTimerIndicator timerIndicator, int delay) { }
        public virtual void SayToAll(string stringId) { }
        public virtual void Spawn(SpawnId spawnId, string npcName, byte numToSpawn, SpawnLocationType locationType, Vector3F pos, short dir = 0, short range = 0, int liveTime = 0, bool despawnAtAttackState = false, bool aerial = false, string pathName = null) { }
        public virtual void GotoWaypoint(byte wayIndex, MoveType moveType) { }
        public virtual void GotoNextWaypoint(MoveType moveType) { }
        public virtual void SetConditionSpawnVariable(string varName, int set, int modify) { }
        public virtual void BroadcastMessage(AiEnv env, int messageType, string param1, string param2, string param3, short rangeAsMeter, TargetIndicator paramObj) { }
        public virtual void Despawn(SpawnId spawnId) { }
        public virtual void FleeFrom(AiEnv env, TargetIndicator indicator, int sec, bool pushState) { }
        public virtual void SpawnOnTarget(AiEnv env, TargetIndicator indicator, SpawnId spawnId, string npcName, byte numToSpawn, short range, int liveTime, bool despawnAtAttackState, int validDistance, bool attackTargetAfterSpawn, int hatePointsToAdd) { }
        public virtual void SwitchTargetByAttackerIndicator(AiEnv env, AttackerIndicator attackerIndicator, int percentToAdd, int pointsToAdd, bool restrictedRange) { }
        public virtual void AddHatePoint(AiEnv env, TargetIndicator indicator, int pointToAdd) { }
        public virtual void UseSkillByAttackerIndicator(AiEnv env, AttackerIndicator indicator, SkillIndicator skill, bool restrictedRange, AiAction aiAction = null) { }
        public virtual void SwitchTarget(AiEnv env, TargetIndicator indicator, int? percentToAdd, int? pointToAdd) { }
        public virtual void SetIdleTimer(int delay) { }
        public virtual void SwitchTargetByClassIndicator(AiEnv env, ClassIndicator classIndicator, int? percentToAdd, int? pointToAdd, bool restrictedRange) { }
        public virtual void SendMessage(AiEnv env, TargetIndicator indicator, int messageType, string param1, string param2, string param3, TargetIndicator paramObj) { }
        public virtual void AttackMostHating(SkillIndicator skill = SkillIndicator.SkilliNone) { }
        public virtual void SpawnOnTargetByAttackerIndicator(AiEnv env, AttackerIndicator indicator, SpawnId spawnId, string npcName, byte numToSpawn, short range, int liveTime, bool despawnAtAttackState, int validDistance, bool attackTargetAfterSpawn, int hatePointsToAdd) { }
        public virtual void RandomMove(int timeToMove) { }
        public virtual void SendSystemMsg(string stinrId) { }
        public virtual void SayToAllStr(string stringId) { }
        public virtual void DisplaySystemMessage(string stringId, string areaName, string param1, string param2, string param3) { }
        public virtual void BroadcastMessageToParty(AiEnv env, int messageType, string param1, string param2, string param3, TargetIndicator paramObj) { }
        public virtual void GotoAlias(string alias, MoveType moveType) { }
        public virtual void ResetHatePoints(bool isExceptMostHating, bool volatileHatepointOnly) { }
        public virtual void TeleportTargetAlias(AiEnv env, TargetIndicator indicator, string alias, bool showFx) { }
        public virtual void TeleportTarget(AiEnv env, TargetIndicator indicator, Vector3F pos, short dir, bool showFx) { }
        public virtual void SpawnOnMultiTarget(SpawnId spawnId, string npcName, byte numToSpawn, short range, int liveTime, bool despawnAtAttackState, OrderIndicator orderIndicator, int validDistance, bool attackTargetAfterSpawn, int hatePointsToAdd) { }
        public virtual void GiveAbysspoint() { }
        public virtual void GiveExp() { }
        public virtual void GiveMoney() { }
        public virtual void GiveWorldScore() { }
        public virtual void ChargeLimitedQuest() { }
        public virtual void ControlDoor(short id, byte method) { }
        public virtual void GiveItemByUserIndicator() { }
        public virtual void ChangeWorldSceneStatus() { }
        public virtual void ResetQueuedActions() { }
        public virtual void GiveScore() { }
        public virtual void GiveItemByObjIndicator() { }
        public virtual void PlayCutsceneByUserIndicator(AiEnv env, UserIndicator target, short cutsceneId, int questId, PlayTargetIndicator targetIndicator, string teleportAlias) { }
        public virtual void OnOffMovingCollision() { }
        public virtual void OnOffWindpath() { }
        public virtual void EnableArea() { }
        public virtual void ReturnToSpawnPoint() { }
        public virtual void CloseDialog(AiEnv env, UserIndicator user) { }
        public virtual void ShoutToAll(string stringId) { }
        public virtual void CloseDirectportal() { }
        public virtual void Say(AiEnv env, UserIndicator user, string stringId) { }
        public virtual void ToggleAttackableStatusFlag() { }
        public virtual void ChangeDirection(byte dir) { }
        #endregion
    }
}
