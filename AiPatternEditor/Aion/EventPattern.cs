using AiPatternEditor.Actions;
using AiPatternEditor.Aion.Enums;
using AiPatternEditor.Conditions;
using Brainiac.Design.Attributes;
using Brainiac.Design.Nodes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml.Serialization;
using static AiPatternEditor.Nodes.Node;

namespace AiPatternEditor.Aion
{
    public class EventPattern : StyledNode, IComparable<EventPattern>
    {
        [DesignerInteger("Priority", "Priority", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("priority", Order = 1)]
        public int Priority { get; set; }
        [DesignerEnum("Action Category", "Action Category", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("action_category", Order = 2)]
        public EventActionCategory ActionCategory { get; set; }
        [DesignerString("Comment", "Comment", "CategoryBasic", DesignerProperty.DisplayMode.NoDisplay, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("comment", Order = 3)]
        public override string CommentText { get; set; }
        [XmlArray("conditions", Order = 4)]
        #region Conditions
        [XmlArrayItem("is_enemy", typeof(IsEnemy))]
        [XmlArrayItem("is_user_class", typeof(IsUserClass))]
        [XmlArrayItem("is_battle_timer_indicator", typeof(IsBattleTimerIndicator))]
        [XmlArrayItem("is_hp_lower_than", typeof(IsHpLowerThan))]
        [XmlArrayItem("set_flag_var", typeof(SetFlagVar))]
        [XmlArrayItem("test_probability", typeof(TestProbability))]
        [XmlArrayItem("is_distance_shorter_than", typeof(IsDistanceShorterThan))]
        [XmlArrayItem("is_waypoint_index", typeof(IsWaypointIndex))]
        [XmlArrayItem("is_race", typeof(IsRace))]
        [XmlArrayItem("set_world_flag_var", typeof(SetWorldFlagVar))]
        [XmlArrayItem("is_message", typeof(IsMessage))]
        [XmlArrayItem("is_skill_count_left", typeof(IsSkillCountLeft))]
        [XmlArrayItem("is_user_flying", typeof(IsUserFlying))]
        [XmlArrayItem("is_hp_in_boundary", typeof(IsHpInBoundary))]
        [XmlArrayItem("is_distance_longer_than", typeof(IsDistanceLongerThan))]
        [XmlArrayItem("is_abnormal_state", typeof(IsAbnormalState))]
        [XmlArrayItem("is_npc_state", typeof(IsNpcState))]
        [XmlArrayItem("unset_flag_var", typeof(UnsetFlagVar))]
        [XmlArrayItem("is_in_abnormal_state", typeof(IsInAbnormalState))]
        [XmlArrayItem("is_obj_in_abnormal_state", typeof(IsObjInAbnormalState))]
        [XmlArrayItem("is_last_waypoint", typeof(IsLastWaypoint))]
        [XmlArrayItem("is_event_skill_category", typeof(IsEventSkillCategory))]
        [XmlArrayItem("is_npc", typeof(IsNpc))]
        [XmlArrayItem("is_event_skill_id", typeof(IsEventSkillId))]
        [XmlArrayItem("is_user", typeof(IsUser))]
        [XmlArrayItem("is_my_curent_target", typeof(IsMyCurentTarget))]
        [XmlArrayItem("unset_world_flag_var", typeof(UnsetWorldFlagVar))]
        [XmlArrayItem("add_intvar", typeof(AddIntvar))]
        [XmlArrayItem("set_intvar_if_larger_than", typeof(SetIntvarIfLargerThan))]
        [XmlArrayItem("set_intvar_if_less_than", typeof(SetIntvarIfLessThan))]
        [XmlArrayItem("is_hyperlink_id", typeof(IsHyperlinkId))]
        [XmlArrayItem("increase_intvar", typeof(IncreaseIntvar))]
        [XmlArrayItem("has_attack_damage_flag", typeof(HasAttackDamageFlag))]
        [XmlArrayItem("decrease_intvar", typeof(DecreaseIntvar))]
        [XmlArrayItem("is_world_flag_var", typeof(IsWorldFlagVar))]
        [XmlArrayItem("is_target_quest_state", typeof(IsTargetQuestState))]
        #endregion
        public List<ACondition> Conditions;
        public bool ConditionsSpecified { get => Conditions.Count > 0; }
        [XmlArray("actions", Order = 5)]
        #region Actions
        [XmlArrayItem("use_skill", typeof(UseSkill))]
        [XmlArrayItem("despawn_self", typeof(DespawnSelf))]
        [XmlArrayItem("do_nothing", typeof(DoNothing))]
        [XmlArrayItem("add_battle_timer", typeof(AddBattleTimer))]
        [XmlArrayItem("say_to_all", typeof(SayToAll))]
        [XmlArrayItem("spawn", typeof(Spawn))]
        [XmlArrayItem("goto_waypoint", typeof(GotoWaypoint))]
        [XmlArrayItem("goto_next_waypoint", typeof(GotoNextWaypoint))]
        [XmlArrayItem("set_condition_spawn_variable", typeof(SetConditionSpawnVariable))]
        [XmlArrayItem("broadcast_message", typeof(BroadcastMessage))]
        [XmlArrayItem("despawn", typeof(Despawn))]
        [XmlArrayItem("flee_from", typeof(FleeFrom))]
        [XmlArrayItem("spawn_on_target", typeof(SpawnOnTarget))]
        [XmlArrayItem("switch_target_by_attacker_indicator", typeof(SwitchTargetByAttackerIndicator))]
        [XmlArrayItem("add_hate_point", typeof(AddHatePoint))]
        [XmlArrayItem("use_skill_by_attacker_indicator", typeof(UseSkillByAttackerIndicator))]
        [XmlArrayItem("switch_target", typeof(SwitchTarget))]
        [XmlArrayItem("set_idle_timer", typeof(SetIdleTimer))]
        [XmlArrayItem("switch_target_by_class_indicator", typeof(SwitchTargetByClassIndicator))]
        [XmlArrayItem("send_message", typeof(SendMessage))]
        [XmlArrayItem("attack_most_hating", typeof(AttackMostHating))]
        [XmlArrayItem("spawn_on_target_by_attacker_indicator", typeof(SpawnOnTargetByAttackerIndicator))]
        [XmlArrayItem("random_move", typeof(RandomMove))]
        [XmlArrayItem("send_system_msg", typeof(SendSystemMsg))]
        [XmlArrayItem("say_to_all_str", typeof(SayToAllStr))]
        [XmlArrayItem("display_system_message", typeof(DisplaySystemMessage))]
        [XmlArrayItem("broadcast_message_to_party", typeof(BroadcastMessageToParty))]
        [XmlArrayItem("goto_alias", typeof(GotoAlias))]
        [XmlArrayItem("reset_hatepoints", typeof(ResetHatePoints))]
        [XmlArrayItem("teleport_target_alias", typeof(TeleportTargetAlias))]
        [XmlArrayItem("teleport_target", typeof(TeleportTarget))]
        [XmlArrayItem("spawn_on_multi_target", typeof(SpawnOnMultiTarget))]
        [XmlArrayItem("give_abysspoint", typeof(GiveAbysspoint))]
        [XmlArrayItem("give_exp", typeof(GiveExp))]
        [XmlArrayItem("give_money", typeof(GiveMoney))]
        [XmlArrayItem("give_world_score", typeof(GiveWorldScore))]
        [XmlArrayItem("charge_limitedquest", typeof(ChargeLimitedQuest))]
        [XmlArrayItem("control_door", typeof(ControlDoor))]
        [XmlArrayItem("give_item_by_user_indicator", typeof(GiveItemByUserIndicator))]
        [XmlArrayItem("change_world_scene_status", typeof(ChangeWorldSceneStatus))]
        [XmlArrayItem("reset_queued_actions", typeof(ResetQueuedActions))]
        [XmlArrayItem("give_score", typeof(GiveScore))]
        [XmlArrayItem("give_item_by_obj_indicator", typeof(GiveItemByObjIndicator))]
        [XmlArrayItem("play_cutscene_by_user_indicator", typeof(PlayCutsceneByUserIndicator))]
        [XmlArrayItem("on_off_moving_collision", typeof(OnOffMovingCollision))]
        [XmlArrayItem("on_off_windpath", typeof(OnOffWindpath))]
        [XmlArrayItem("enable_area", typeof(EnableArea))]
        [XmlArrayItem("return_to_spawn_point", typeof(ReturnToSpawnPoint))]
        [XmlArrayItem("close_dialog", typeof(CloseDialog))]
        [XmlArrayItem("shout_to_all", typeof(ShoutToAll))]
        [XmlArrayItem("close_directportal", typeof(CloseDirectportal))]
        [XmlArrayItem("say", typeof(Say))]
        [XmlArrayItem("toggle_attackable_status_flag", typeof(ToggleAttackableStatusFlag))]
        [XmlArrayItem("change_direction", typeof(ChangeDirection))]
        #endregion
        public List<AAction> Actions;
        public bool ActionsSpecified { get => Actions.Count > 0; }
        private static Brush _theBackgroundBrush = new SolidBrush(Color.FromArgb(149, 55, 53));
        private static Brush _theDraggedBackgroundBrush = new SolidBrush(Color.FromArgb(123, 45, 44));

        protected ConnectorPatternInteract _genericChildren;
        public ConnectorPatternInteract GenericChildren => _genericChildren;
        public EventPattern() : this("Pattern", "Pattern")
        {
            Conditions = new List<ACondition>();
            Actions = new List<AAction>();
        }
        public EventPattern(string label, string description) : base(null, _theBackgroundBrush, _theDraggedBackgroundBrush, label, true, description)
        {
            _genericChildren = new ConnectorPatternInteract(_children, string.Empty, "GenericChildren");
        }
        public int CompareTo(EventPattern other) => Priority.CompareTo(other.Priority);
    }
}
