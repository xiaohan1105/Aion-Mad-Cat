using AiCore.Templates.Events;
using System.Xml.Serialization;

namespace AiCore.Templates
{
    public class BaseEventHandlers : EventHandlers
    {
        [XmlElement("on_see_user", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeUserEvent { get; set; }
        [XmlElement("on_enter_attack_state", typeof(OnBaseEvent))]
        public override AOnEvent OnEnterAttackStateEvent { get; set; }
        [XmlElement("on_battle_timer", typeof(OnBaseEvent))]
        public override AOnEvent OnBattleTimerEvent { get; set; }
        [XmlElement("on_wake_up", typeof(OnBaseEvent))]
        public override AOnEvent OnWakeUpEvent { get; set; }
        [XmlElement("on_arrived_at_waypoint", typeof(OnBaseEvent))]
        public override AOnEvent OnArrivedAtWaypointEvent { get; set; }
        [XmlElement("on_die", typeof(OnBaseEvent))]
        public override AOnEvent OnDieEvent { get; set; }
        [XmlElement("on_message", typeof(OnBaseEvent))]
        public override AOnEvent OnMessageEvent { get; set; }
        [XmlElement("on_attacked", typeof(OnBaseEvent))]
        public override AOnEvent OnAttackedEvent { get; set; }
        [XmlElement("on_spelled", typeof(OnBaseEvent))]
        public override AOnEvent OnSpelledEvent { get; set; }
        [XmlElement("on_see_friend_attacked", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeFriendAttackedEvent { get; set; }
        [XmlElement("on_friend_spelled", typeof(OnBaseEvent))]
        public override AOnEvent OnFriendSpelledEvent { get; set; }
        [XmlElement("on_leave_attack_state", typeof(OnBaseEvent))]
        public override AOnEvent OnLeaveAttackStateEvent { get; set; }
        [XmlElement("on_killed_by_user", typeof(OnBaseEvent))]
        public override AOnEvent OnKilledByUserEvent { get; set; }
        [XmlElement("on_enter_abnormal_state", typeof(OnBaseEvent))]
        public override AOnEvent OnEnterAbnormalStateEvent { get; set; }
        [XmlElement("on_sense_friend_killed_by_user", typeof(OnBaseEvent))]
        public override AOnEvent OnSenseFriendKilledByUserEvent { get; set; }
        [XmlElement("on_killed_by_npc", typeof(OnBaseEvent))]
        public override AOnEvent OnKilledByNpcEvent { get; set; }
        [XmlElement("on_stop_to_flee", typeof(OnBaseEvent))]
        public override AOnEvent OnStopToFleeEvent { get; set; }
        [XmlElement("on_see_user_move", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeUserMoveEvent { get; set; }
        [XmlElement("on_idle_timer", typeof(OnBaseEvent))]
        public override AOnEvent OnIdleTimerEvent { get; set; }
        [XmlElement("on_enter_idle_state", typeof(OnBaseEvent))]
        public override AOnEvent OnEnterIdleStateEvent { get; set; }
        [XmlElement("on_despawn", typeof(OnBaseEvent))]
        public override AOnEvent OnDespawnEvent { get; set; }
        [XmlElement("on_see_npc", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeNpcEvent { get; set; }
        [XmlElement("on_see_friend_attacking", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeFriendAttackingEvent { get; set; }
        [XmlElement("on_friend_spelling", typeof(OnBaseEvent))]
        public override AOnEvent OnFriendSpellingEvent { get; set; }
        [XmlElement("on_stop_to_random_move", typeof(OnBaseEvent))]
        public override AOnEvent OnStopToRandomMoveEvent { get; set; }
        [XmlElement("on_talked_by_user", typeof(OnBaseEvent))]
        public override AOnEvent OnTalkedByUserEvent { get; set; }
        [XmlElement("on_most_hating_updated", typeof(OnBaseEvent))]
        public override AOnEvent OnMostHatingUpdatedEvent { get; set; }
        [XmlElement("on_see_npc_move", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeNpcMoveEvent { get; set; }
        [XmlElement("on_see_friend_killed_by_user", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeFriendKilledByUserEvent { get; set; }
        [XmlElement("on_see_spell", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeSpellEvent { get; set; }
        [XmlElement("on_leave_abnormal_state", typeof(OnBaseEvent))]
        public override AOnEvent OnLeaveAbnormalStateEvent { get; set; }
        [XmlElement("on_damaged", typeof(OnBaseEvent))]
        public override AOnEvent OnDamagedEvent { get; set; }
        [XmlElement("on_friend_enter_attack_state", typeof(OnBaseEvent))]
        public override AOnEvent OnFriendEnterAttackStateEvent { get; set; }
        [XmlElement("on_casted", typeof(OnBaseEvent))]
        public override AOnEvent OnCastedEvent { get; set; }
        [XmlElement("on_arrived_at_point", typeof(OnBaseEvent))]
        public override AOnEvent OnArrivedAtPointEvent { get; set; }
        [XmlElement("on_enter_return_sp", typeof(OnBaseEvent))]
        public override AOnEvent OnEnterReturnSpEvent { get; set; }
        [XmlElement("on_leave_return_sp", typeof(OnBaseEvent))]
        public override AOnEvent OnLeaveReturnSpEvent { get; set; }
        [XmlElement("on_hyperlink_clicked", typeof(OnBaseEvent))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        [XmlElement("on_quest_finished", typeof(OnBaseEvent))]
        public override AOnEvent OnQuestFinishedEvent { get; set; }
        [XmlElement("on_user_leave_sensory_area", typeof(OnBaseEvent))]
        public override AOnEvent OnUserLeaveSensoryAreaEvent { get; set; }
        [XmlElement("on_user_enter_sensory_area", typeof(OnBaseEvent))]
        public override AOnEvent OnUserEnterSensoryAreaEvent { get; set; }
        [XmlElement("on_see_attacked", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeAttackedEvent { get; set; }
        [XmlElement("on_see_master_spelled", typeof(OnBaseEvent))]
        public override AOnEvent OnSeeMasterSpelledEvent { get; set; }
        [XmlElement("on_healed_by_user", typeof(OnBaseEvent))]
        public override AOnEvent OnHealedByUserEvent { get; set; }
        [XmlElement("on_leave_wakeup_state", typeof(OnBaseEvent))]
        public override AOnEvent OnLeaveWakeupStateEvent { get; set; }
        [XmlElement("on_enter_wakeup_state", typeof(OnBaseEvent))]
        public override AOnEvent OnEnterWakeupStateEvent { get; set; }
        [XmlElement("on_party_mbr_attacking", typeof(OnBaseEvent))]
        public override AOnEvent OnPartyMbrAttackingEvent { get; set; }
        [XmlElement("on_party_mbr_attacked", typeof(OnBaseEvent))]
        public override AOnEvent OnPartyMbrAttackedEvent { get; set; }
        [XmlElement("on_party_mbr_spelled", typeof(OnBaseEvent))]
        public override AOnEvent OnPartyMbrSpelledEvent { get; set; }
        [XmlElement("on_party_mbr_enter_attack_state", typeof(OnBaseEvent))]
        public override AOnEvent OnPartyMbrEnterAttackStateEvent { get; set; }
        [XmlElement("on_gauge_begin", typeof(OnBaseEvent))]
        public override AOnEvent OnGaugeBeginEvent { get; set; }
        [XmlElement("on_gauge_stop", typeof(OnBaseEvent))]
        public override AOnEvent OnGaugeStopEvent { get; set; }
        [XmlElement("on_gauge_end", typeof(OnBaseEvent))]
        public override AOnEvent OnGaugeEndEvent { get; set; }
        [XmlElement("on_master_attacked", typeof(OnBaseEvent))]
        public override AOnEvent OnMasterAttackedEvent { get; set; }
        [XmlElement("on_goto_sp", typeof(OnBaseEvent))]
        public override AOnEvent OnGotoSpEvent { get; set; }
        [XmlElement("on_end_feared", typeof(OnBaseEvent))]
        public override AOnEvent OnEndFearedEvent { get; set; }
        [XmlElement("on_quit_cutscene", typeof(OnBaseEvent))]
        public override AOnEvent OnQuitCutsceneEvent { get; set; }
    }
}
