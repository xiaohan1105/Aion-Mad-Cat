using AiPatternEditor.Actions;
using AiPatternEditor.Conditions;
using AiPatternEditor.Events;
using AiPatternEditor.Properties;
using Brainiac.Design;

namespace AiPatternEditor.Aion
{
    public class AionPlugin : Plugin
    {
        public AionPlugin()
        {
            // register resource manager
            AddResourceManager(Resources.ResourceManager);
            /*
             * GROUPS
            */
            NodeGroup actions = new NodeGroup(Resources.NodeGroupActions, NodeIcon.Action, null);
            _nodeGroups.Add(actions);

            NodeGroup conditions = new NodeGroup(Resources.NodeGroupConditions, NodeIcon.Condition, null);
            _nodeGroups.Add(conditions);

            //NodeGroup decorators = new NodeGroup(Resources.NodeGroupDecorators, NodeIcon.Decorator, null);
            //_nodeGroups.Add(decorators);

            NodeGroup events = new NodeGroup(Resources.NodeGroupSelectors, NodeIcon.Impulse, null);
            _nodeGroups.Add(events);

            //NodeGroup sequences = new NodeGroup(Resources.NodeGroupSequences, NodeIcon.Sequence, null);
            //_nodeGroups.Add(sequences);

            _nodeTags.Add(new NodeTag(NodeTagType.Node, typeof(EventPattern), "Pattern"));

            /*
             * ACTIONS
            */
            actions.Items.Add(typeof(UseSkill));
            actions.Items.Add(typeof(DespawnSelf));
            actions.Items.Add(typeof(DoNothing));
            actions.Items.Add(typeof(AddBattleTimer));
            actions.Items.Add(typeof(SayToAll));
            actions.Items.Add(typeof(Spawn));
            actions.Items.Add(typeof(GotoWaypoint));
            actions.Items.Add(typeof(GotoNextWaypoint));
            actions.Items.Add(typeof(SetConditionSpawnVariable));
            actions.Items.Add(typeof(BroadcastMessage));
            actions.Items.Add(typeof(Despawn));
            actions.Items.Add(typeof(FleeFrom));
            actions.Items.Add(typeof(SpawnOnTarget));
            actions.Items.Add(typeof(SwitchTargetByAttackerIndicator));
            actions.Items.Add(typeof(AddHatePoint));
            actions.Items.Add(typeof(UseSkillByAttackerIndicator));
            actions.Items.Add(typeof(SwitchTarget));
            actions.Items.Add(typeof(SetIdleTimer));
            actions.Items.Add(typeof(SwitchTargetByClassIndicator));
            actions.Items.Add(typeof(SendMessage));
            actions.Items.Add(typeof(AttackMostHating));
            actions.Items.Add(typeof(SpawnOnTargetByAttackerIndicator));
            actions.Items.Add(typeof(RandomMove));
            actions.Items.Add(typeof(SendSystemMsg));
            actions.Items.Add(typeof(SayToAllStr));
            actions.Items.Add(typeof(DisplaySystemMessage));
            actions.Items.Add(typeof(BroadcastMessageToParty));
            actions.Items.Add(typeof(GotoAlias));
            actions.Items.Add(typeof(ResetHatePoints));
            actions.Items.Add(typeof(TeleportTargetAlias));
            actions.Items.Add(typeof(TeleportTarget));
            actions.Items.Add(typeof(SpawnOnMultiTarget));
            actions.Items.Add(typeof(GiveAbysspoint));
            actions.Items.Add(typeof(GiveExp));
            actions.Items.Add(typeof(GiveMoney));
            actions.Items.Add(typeof(GiveWorldScore));
            actions.Items.Add(typeof(ChargeLimitedQuest));
            actions.Items.Add(typeof(ControlDoor));
            actions.Items.Add(typeof(GiveItemByUserIndicator));
            actions.Items.Add(typeof(ChangeWorldSceneStatus));
            actions.Items.Add(typeof(ResetQueuedActions));
            actions.Items.Add(typeof(GiveScore));
            actions.Items.Add(typeof(GiveItemByObjIndicator));
            actions.Items.Add(typeof(PlayCutsceneByUserIndicator));
            actions.Items.Add(typeof(OnOffMovingCollision));
            actions.Items.Add(typeof(OnOffWindpath));
            actions.Items.Add(typeof(EnableArea));
            actions.Items.Add(typeof(ReturnToSpawnPoint));
            actions.Items.Add(typeof(CloseDialog));
            actions.Items.Add(typeof(ShoutToAll));
            actions.Items.Add(typeof(CloseDirectportal));
            actions.Items.Add(typeof(Say));
            actions.Items.Add(typeof(ToggleAttackableStatusFlag));
            actions.Items.Add(typeof(ChangeDirection));

            /*
             * CONDITIONS
            */
            conditions.Items.Add(typeof(IsEnemy));
            conditions.Items.Add(typeof(IsUserClass));
            conditions.Items.Add(typeof(IsBattleTimerIndicator));
            conditions.Items.Add(typeof(IsHpLowerThan));
            conditions.Items.Add(typeof(SetFlagVar));
            conditions.Items.Add(typeof(TestProbability));
            conditions.Items.Add(typeof(IsDistanceShorterThan));
            conditions.Items.Add(typeof(IsWaypointIndex));
            conditions.Items.Add(typeof(IsRace));
            conditions.Items.Add(typeof(SetWorldFlagVar));
            conditions.Items.Add(typeof(IsMessage));
            conditions.Items.Add(typeof(IsSkillCountLeft));
            conditions.Items.Add(typeof(IsUserFlying));
            conditions.Items.Add(typeof(IsHpInBoundary));
            conditions.Items.Add(typeof(IsDistanceLongerThan));
            conditions.Items.Add(typeof(IsAbnormalState));
            conditions.Items.Add(typeof(IsNpcState));
            conditions.Items.Add(typeof(UnsetFlagVar));
            conditions.Items.Add(typeof(IsInAbnormalState));
            conditions.Items.Add(typeof(IsObjInAbnormalState));
            conditions.Items.Add(typeof(IsLastWaypoint));
            conditions.Items.Add(typeof(IsEventSkillCategory));
            conditions.Items.Add(typeof(IsNpc));
            conditions.Items.Add(typeof(IsEventSkillId));
            conditions.Items.Add(typeof(IsUser));
            conditions.Items.Add(typeof(IsMyCurentTarget));
            conditions.Items.Add(typeof(UnsetWorldFlagVar));
            conditions.Items.Add(typeof(AddIntvar));
            conditions.Items.Add(typeof(SetIntvarIfLargerThan));
            conditions.Items.Add(typeof(SetIntvarIfLessThan));
            conditions.Items.Add(typeof(IsHyperlinkId));
            conditions.Items.Add(typeof(IncreaseIntvar));
            conditions.Items.Add(typeof(HasAttackDamageFlag));
            conditions.Items.Add(typeof(DecreaseIntvar));
            conditions.Items.Add(typeof(IsWorldFlagVar));
            conditions.Items.Add(typeof(IsTargetQuestState));

            /*
             * EVENTS
            */
            events.Items.Add(typeof(OnSeeUser));
            events.Items.Add(typeof(OnEnterAttackState));
            events.Items.Add(typeof(OnBattleTimer));
            events.Items.Add(typeof(OnWakeUp));
            events.Items.Add(typeof(OnArrivedAtWaypoint));
            events.Items.Add(typeof(OnDie));
            events.Items.Add(typeof(OnMessage));
            events.Items.Add(typeof(OnAttacked));
            events.Items.Add(typeof(OnSpelled));
            events.Items.Add(typeof(OnSeeFriendAttacked));
            events.Items.Add(typeof(OnFriendSpelled));
            events.Items.Add(typeof(OnLeaveAttackState));
            events.Items.Add(typeof(OnKilledByUser));
            events.Items.Add(typeof(OnEnterAbnormalState));
            events.Items.Add(typeof(OnSenseFriendKilledByUser));
            events.Items.Add(typeof(OnKilledByNpc));
            events.Items.Add(typeof(OnStopToFlee));
            events.Items.Add(typeof(OnSeeUserMove));
            events.Items.Add(typeof(OnIdleTimer));
            events.Items.Add(typeof(OnEnterIdleState));
            events.Items.Add(typeof(OnDespawn));
            events.Items.Add(typeof(OnSeeNpc));
            events.Items.Add(typeof(OnSeeFriendAttacking));
            events.Items.Add(typeof(OnFriendSpelling));
            events.Items.Add(typeof(OnStopToRandomMove));
            events.Items.Add(typeof(OnTalkedByUser));
            events.Items.Add(typeof(OnMostHatingUpdated));
            events.Items.Add(typeof(OnSeeNpcMove));
            events.Items.Add(typeof(OnSeeFriendKilledByUser));
            events.Items.Add(typeof(OnSeeSpell));
            events.Items.Add(typeof(OnLeaveAbnormalState));
            events.Items.Add(typeof(OnDamaged));
            events.Items.Add(typeof(OnFriendEnterAttackState));
            events.Items.Add(typeof(OnCasted));
            events.Items.Add(typeof(OnArrivedAtPoint));
            events.Items.Add(typeof(OnEnterReturnSp));
            events.Items.Add(typeof(OnLeaveReturnSp));
            events.Items.Add(typeof(OnHyperlinkClicked));
            events.Items.Add(typeof(OnQuestFinished));
            events.Items.Add(typeof(OnUserLeaveSensoryArea));
            events.Items.Add(typeof(OnUserEnterSensoryArea));
            events.Items.Add(typeof(OnSeeAttacked));
            events.Items.Add(typeof(OnSeeMasterSpelled));
            events.Items.Add(typeof(OnHealedByUser));
            events.Items.Add(typeof(OnLeaveWakeupState));
            events.Items.Add(typeof(OnEnterWakeupState));
            events.Items.Add(typeof(OnPartyMbrAttacking));
            events.Items.Add(typeof(OnPartyMbrAttacked));
            events.Items.Add(typeof(OnPartyMbrSpelled));
            events.Items.Add(typeof(OnPartyMbrEnterAttackState));
            events.Items.Add(typeof(OnGaugeBegin));
            events.Items.Add(typeof(OnGaugeStop));
            events.Items.Add(typeof(OnGaugeEnd));
            events.Items.Add(typeof(OnMasterAttacked));


            // register all the file managers
            _fileManagers.Add(new FileManagerInfo(typeof(AionXmlFileManager), "Behaviour XML (*.xml)|*.xml", ".xml"));

            // register all the exporters
            _exporters.Add(new ExporterInfo(typeof(Brainiac.Design.Exporters.ExporterCs), "C# Behavior Exporter (Assign Properties)", true, "C#Properties"));
            _exporters.Add(new ExporterInfo(typeof(Brainiac.Design.Exporters.ExporterCsUseParameters), "C# Behavior Exporter (Use Parameters)", true, "C#Parameters"));
        }
    }
}
