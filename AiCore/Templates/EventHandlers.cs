using AiCore.Templates.Events;
using System.Xml.Serialization;

namespace AiCore.Templates
{
    public abstract class EventHandlers
    {
        [XmlIgnore]
        public abstract AOnEvent OnSeeUserEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnEnterAttackStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnBattleTimerEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnWakeUpEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnArrivedAtWaypointEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnDieEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnMessageEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnAttackedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSpelledEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeFriendAttackedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnFriendSpelledEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnLeaveAttackStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnKilledByUserEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnEnterAbnormalStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSenseFriendKilledByUserEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnKilledByNpcEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnStopToFleeEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeUserMoveEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnIdleTimerEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnEnterIdleStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnDespawnEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeNpcEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeFriendAttackingEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnFriendSpellingEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnStopToRandomMoveEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnTalkedByUserEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnMostHatingUpdatedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeNpcMoveEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeFriendKilledByUserEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeSpellEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnLeaveAbnormalStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnDamagedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnFriendEnterAttackStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnCastedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnArrivedAtPointEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnEnterReturnSpEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnLeaveReturnSpEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnHyperlinkClickedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnQuestFinishedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnUserLeaveSensoryAreaEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnUserEnterSensoryAreaEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeAttackedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnSeeMasterSpelledEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnHealedByUserEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnLeaveWakeupStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnEnterWakeupStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnPartyMbrAttackingEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnPartyMbrAttackedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnPartyMbrSpelledEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnPartyMbrEnterAttackStateEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnGaugeBeginEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnGaugeStopEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnGaugeEndEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnMasterAttackedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnGotoSpEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnEndFearedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnQuitCutsceneEvent { get; set; }

        public void PostDeserialize()
        {
            OnSeeUserEvent?.PostDeserialize();
            OnEnterAttackStateEvent?.PostDeserialize();
            OnBattleTimerEvent?.PostDeserialize();
            OnWakeUpEvent?.PostDeserialize();
            OnArrivedAtWaypointEvent?.PostDeserialize();
            OnDieEvent?.PostDeserialize();
            OnMessageEvent?.PostDeserialize();
            OnAttackedEvent?.PostDeserialize();
            OnSpelledEvent?.PostDeserialize();
            OnSeeFriendAttackedEvent?.PostDeserialize();
            OnFriendSpelledEvent?.PostDeserialize();
            OnLeaveAttackStateEvent?.PostDeserialize();
            OnKilledByUserEvent?.PostDeserialize();
            OnEnterAbnormalStateEvent?.PostDeserialize();
            OnSenseFriendKilledByUserEvent?.PostDeserialize();
            OnKilledByNpcEvent?.PostDeserialize();
            OnStopToFleeEvent?.PostDeserialize();
            OnSeeUserMoveEvent?.PostDeserialize();
            OnIdleTimerEvent?.PostDeserialize();
            OnEnterIdleStateEvent?.PostDeserialize();
            OnDespawnEvent?.PostDeserialize();
            OnSeeNpcEvent?.PostDeserialize();
            OnSeeFriendAttackingEvent?.PostDeserialize();
            OnFriendSpellingEvent?.PostDeserialize();
            OnStopToRandomMoveEvent?.PostDeserialize();
            OnTalkedByUserEvent?.PostDeserialize();
            OnMostHatingUpdatedEvent?.PostDeserialize();
            OnSeeNpcMoveEvent?.PostDeserialize();
            OnSeeFriendKilledByUserEvent?.PostDeserialize();
            OnSeeSpellEvent?.PostDeserialize();
            OnLeaveAbnormalStateEvent?.PostDeserialize();
            OnDamagedEvent?.PostDeserialize();
            OnFriendEnterAttackStateEvent?.PostDeserialize();
            OnCastedEvent?.PostDeserialize();
            OnArrivedAtPointEvent?.PostDeserialize();
            OnEnterReturnSpEvent?.PostDeserialize();
            OnLeaveReturnSpEvent?.PostDeserialize();
            OnHyperlinkClickedEvent?.PostDeserialize();
            OnQuestFinishedEvent?.PostDeserialize();
            OnUserLeaveSensoryAreaEvent?.PostDeserialize();
            OnUserEnterSensoryAreaEvent?.PostDeserialize();
            OnSeeAttackedEvent?.PostDeserialize();
            OnSeeMasterSpelledEvent?.PostDeserialize();
            OnHealedByUserEvent?.PostDeserialize();
            OnLeaveWakeupStateEvent?.PostDeserialize();
            OnEnterWakeupStateEvent?.PostDeserialize();
            OnPartyMbrAttackingEvent?.PostDeserialize();
            OnPartyMbrAttackedEvent?.PostDeserialize();
            OnPartyMbrSpelledEvent?.PostDeserialize();
            OnPartyMbrEnterAttackStateEvent?.PostDeserialize();
            OnGaugeBeginEvent?.PostDeserialize();
            OnGaugeStopEvent?.PostDeserialize();
            OnGaugeEndEvent?.PostDeserialize();
            OnMasterAttackedEvent?.PostDeserialize();
            OnGotoSpEvent?.PostDeserialize();
            OnEndFearedEvent?.PostDeserialize();
            OnQuitCutsceneEvent?.PostDeserialize();
        }
    }
}
