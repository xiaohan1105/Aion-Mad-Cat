using AiPatternEditor.Events;
using System.Xml.Serialization;

namespace AiPatternEditor.Aion
{
    [XmlRoot("event_handlers")]
    public class EventHandlers
    {
        [XmlElement("on_see_user")]
        public OnSeeUser OnSeeUserEvent;
        [XmlElement("on_enter_attack_state")]
        public OnEnterAttackState OnEnterAttackStateEvent;
        [XmlElement("on_battle_timer")]
        public OnBattleTimer OnBattleTimerEvent;
        [XmlElement("on_wake_up")]
        public OnWakeUp OnWakeUpEvent;
        [XmlElement("on_arrived_at_waypoint")]
        public OnArrivedAtWaypoint OnArrivedAtWaypointEvent;
        [XmlElement("on_die")]
        public OnDie OnDieEvent;
        [XmlElement("on_message")]
        public OnMessage OnMessageEvent;
        [XmlElement("on_attacked")]
        public OnAttacked OnAttackedEvent;
        [XmlElement("on_spelled")]
        public OnSpelled OnSpelledEvent;
        [XmlElement("on_see_friend_attacked")]
        public OnSeeFriendAttacked OnSeeFriendAttackedEvent;
        [XmlElement("on_friend_spelled")]
        public OnFriendSpelled OnFriendSpelledEvent;
        [XmlElement("on_leave_attack_state")]
        public OnLeaveAttackState OnLeaveAttackStateEvent;
        [XmlElement("on_killed_by_user")]
        public OnKilledByUser OnKilledByUserEvent;
        [XmlElement("on_enter_abnormal_state")]
        public OnEnterAbnormalState OnEnterAbnormalStateEvent;
        [XmlElement("on_sense_friend_killed_by_user")]
        public OnSenseFriendKilledByUser OnSenseFriendKilledByUserEvent;
        [XmlElement("on_killed_by_npc")]
        public OnKilledByNpc OnKilledByNpcEvent;
        [XmlElement("on_stop_to_flee")]
        public OnStopToFlee OnStopToFleeEvent;
        [XmlElement("on_see_user_move")]
        public OnSeeUserMove OnSeeUserMoveEvent;
        [XmlElement("on_idle_timer")]
        public OnIdleTimer OnIdleTimerEvent;
        [XmlElement("on_enter_idle_state")]
        public OnEnterIdleState OnEnterIdleStateEvent;
        [XmlElement("on_despawn")]
        public OnDespawn OnDespawnEvent;
        [XmlElement("on_see_npc")]
        public OnSeeNpc OnSeeNpcEvent;
        [XmlElement("on_see_friend_attacking")]
        public OnSeeFriendAttacking OnSeeFriendAttackingEvent;
        [XmlElement("on_friend_spelling")]
        public OnFriendSpelling OnFriendSpellingEvent;
        [XmlElement("on_stop_to_random_move")]
        public OnStopToRandomMove OnStopToRandomMoveEvent;
        [XmlElement("on_talked_by_user")]
        public OnTalkedByUser OnTalkedByUserEvent;
        [XmlElement("on_most_hating_updated")]
        public OnMostHatingUpdated OnMostHatingUpdatedEvent;
        [XmlElement("on_see_npc_move")]
        public OnSeeNpcMove OnSeeNpcMoveEvent;
        [XmlElement("on_see_friend_killed_by_user")]
        public OnSeeFriendKilledByUser OnSeeFriendKilledByUserEvent;
        [XmlElement("on_see_spell")]
        public OnSeeSpell OnSeeSpellEvent;
        [XmlElement("on_leave_abnormal_state")]
        public OnLeaveAbnormalState OnLeaveAbnormalStateEvent;
        [XmlElement("on_damaged")]
        public OnDamaged OnDamagedEvent;
        [XmlElement("on_friend_enter_attack_state")]
        public OnFriendEnterAttackState OnFriendEnterAttackStateEvent;
        [XmlElement("on_casted")]
        public OnCasted OnCastedEvent;
        [XmlElement("on_arrived_at_point")]
        public OnArrivedAtPoint OnArrivedAtPointEvent;
        [XmlElement("on_enter_return_sp")]
        public OnEnterReturnSp OnEnterReturnSpEvent;
        [XmlElement("on_leave_return_sp")]
        public OnLeaveReturnSp OnLeaveReturnSpEvent;
        [XmlElement("on_hyperlink_clicked")]
        public OnHyperlinkClicked OnHyperlinkClickedEvent;
        [XmlElement("on_quest_finished")]
        public OnQuestFinished OnQuestFinishedEvent;
        [XmlElement("on_user_leave_sensory_area")]
        public OnUserLeaveSensoryArea OnUserLeaveSensoryAreaEvent;
        [XmlElement("on_user_enter_sensory_area")]
        public OnUserEnterSensoryArea OnUserEnterSensoryAreaEvent;
        [XmlElement("on_see_attacked")]
        public OnSeeAttacked OnSeeAttackedEvent;
        [XmlElement("on_see_master_spelled")]
        public OnSeeMasterSpelled OnSeeMasterSpelledEvent;
        [XmlElement("on_healed_by_user")]
        public OnHealedByUser OnHealedByUserEvent;
        [XmlElement("on_leave_wakeup_state")]
        public OnLeaveWakeupState OnLeaveWakeupStateEvent;
        [XmlElement("on_enter_wakeup_state")]
        public OnEnterWakeupState OnEnterWakeupStateEvent;
        [XmlElement("on_party_mbr_attacking")]
        public OnPartyMbrAttacking OnPartyMbrAttackingEvent;
        [XmlElement("on_party_mbr_attacked")]
        public OnPartyMbrAttacked OnPartyMbrAttackedEvent;
        [XmlElement("on_party_mbr_spelled")]
        public OnPartyMbrSpelled OnPartyMbrSpelledEvent;
        [XmlElement("on_party_mbr_enter_attack_state")]
        public OnPartyMbrEnterAttackState OnPartyMbrEnterAttackStateEvent;
        [XmlElement("on_gauge_begin")]
        public OnGaugeBegin OnGaugeBeginEvent;
        [XmlElement("on_gauge_stop")]
        public OnGaugeStop OnGaugeStopEvent;
        [XmlElement("on_gauge_end")]
        public OnGaugeEnd OnGaugeEndEvent;
        [XmlElement("on_master_attacked")]
        public OnMasterAttacked OnMasterAttackedEvent;
    }
}
