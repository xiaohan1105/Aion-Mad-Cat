using AiCore.Templates;
using AiCore.Templates.Actions;
using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Templates.Actions;
using GameWorldServer.Model.Ai.Templates.Conditions;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates
{
    public class GameEventPattern : EventPattern
    {
        [XmlArray("conditions", Order = 4)]
        #region Conditions
        [XmlArrayItem("is_enemy", typeof(GameIsEnemy))]
        [XmlArrayItem("is_user_class", typeof(GameIsUserClass))]
        [XmlArrayItem("is_battle_timer_indicator", typeof(GameIsBattleTimerIndicator))]
        [XmlArrayItem("is_hp_lower_than", typeof(GameIsHpLowerThan))]
        [XmlArrayItem("set_flag_var", typeof(GameSetFlagVar))]
        [XmlArrayItem("test_probability", typeof(GameTestProbability))]
        [XmlArrayItem("is_distance_shorter_than", typeof(GameIsDistanceShorterThan))]
        [XmlArrayItem("is_waypoint_index", typeof(GameIsWaypointIndex))]
        [XmlArrayItem("is_race", typeof(GameIsRace))]
        [XmlArrayItem("set_world_flag_var", typeof(GameSetWorldFlagVar))]
        [XmlArrayItem("is_message", typeof(GameIsMessage))]
        [XmlArrayItem("is_skill_count_left", typeof(GameIsSkillCountLeft))]
        [XmlArrayItem("is_user_flying", typeof(GameIsUserFlying))]
        [XmlArrayItem("is_hp_in_boundary", typeof(GameIsHpInBoundary))]
        [XmlArrayItem("is_distance_longer_than", typeof(GameIsDistanceLongerThan))]
        [XmlArrayItem("is_abnormal_state", typeof(GameIsAbnormalState))]
        [XmlArrayItem("is_npc_state", typeof(GameIsNpcState))]
        [XmlArrayItem("unset_flag_var", typeof(GameUnsetFlagVar))]
        [XmlArrayItem("is_in_abnormal_state", typeof(GameIsInAbnormalState))]
        [XmlArrayItem("is_obj_in_abnormal_state", typeof(GameIsObjInAbnormalState))]
        [XmlArrayItem("is_last_waypoint", typeof(GameIsLastWaypoint))]
        [XmlArrayItem("is_event_skill_category", typeof(GameIsEventSkillCategory))]
        [XmlArrayItem("is_npc", typeof(GameIsNpc))]
        [XmlArrayItem("is_event_skill_id", typeof(GameIsEventSkillId))]
        [XmlArrayItem("is_user", typeof(GameIsUser))]
        [XmlArrayItem("is_my_curent_target", typeof(GameIsMyCurentTarget))]
        [XmlArrayItem("unset_world_flag_var", typeof(GameUnsetWorldFlagVar))]
        [XmlArrayItem("add_intvar", typeof(GameAddIntvar))]
        [XmlArrayItem("set_intvar_if_larger_than", typeof(GameSetIntvarIfLargerThan))]
        [XmlArrayItem("set_intvar_if_less_than", typeof(GameSetIntvarIfLessThan))]
        [XmlArrayItem("is_hyperlink_id", typeof(GameIsHyperlinkId))]
        [XmlArrayItem("increase_intvar", typeof(GameIncreaseIntvar))]
        [XmlArrayItem("has_attack_damage_flag", typeof(GameHasAttackDamageFlag))]
        [XmlArrayItem("decrease_intvar", typeof(GameDecreaseIntvar))]
        [XmlArrayItem("is_world_flag_var", typeof(GameIsWorldFlagVar))]
        [XmlArrayItem("is_target_quest_state", typeof(GameIsTargetQuestState))]
        #endregion
        public override List<ACondition> Conditions { get; set; }
        [XmlArray("actions", Order = 5)]
        #region Actions
        [XmlArrayItem("use_skill", typeof(GameUseSkill))]
        [XmlArrayItem("despawn_self", typeof(GameDespawnSelf))]
        [XmlArrayItem("do_nothing", typeof(GameDoNothing))]
        [XmlArrayItem("add_battle_timer", typeof(GameAddBattleTimer))]
        [XmlArrayItem("say_to_all", typeof(GameSayToAll))]
        [XmlArrayItem("spawn", typeof(GameSpawn))]
        [XmlArrayItem("goto_waypoint", typeof(GameGotoWaypoint))]
        [XmlArrayItem("goto_next_waypoint", typeof(GameGotoNextWaypoint))]
        [XmlArrayItem("set_condition_spawn_variable", typeof(GameSetConditionSpawnVariable))]
        [XmlArrayItem("broadcast_message", typeof(GameBroadcastMessage))]
        [XmlArrayItem("despawn", typeof(GameDespawn))]
        [XmlArrayItem("flee_from", typeof(GameFleeFrom))]
        [XmlArrayItem("spawn_on_target", typeof(GameSpawnOnTarget))]
        [XmlArrayItem("switch_target_by_attacker_indicator", typeof(GameSwitchTargetByAttackerIndicator))]
        [XmlArrayItem("add_hate_point", typeof(GameAddHatePoint))]
        [XmlArrayItem("use_skill_by_attacker_indicator", typeof(GameUseSkillByAttackerIndicator))]
        [XmlArrayItem("switch_target", typeof(GameSwitchTarget))]
        [XmlArrayItem("set_idle_timer", typeof(GameSetIdleTimer))]
        [XmlArrayItem("switch_target_by_class_indicator", typeof(GameSwitchTargetByClassIndicator))]
        [XmlArrayItem("send_message", typeof(GameSendMessage))]
        [XmlArrayItem("attack_most_hating", typeof(GameAttackMostHating))]
        [XmlArrayItem("spawn_on_target_by_attacker_indicator", typeof(GameSpawnOnTargetByAttackerIndicator))]
        [XmlArrayItem("random_move", typeof(GameRandomMove))]
        [XmlArrayItem("send_system_msg", typeof(GameSendSystemMsg))]
        [XmlArrayItem("say_to_all_str", typeof(GameSayToAllStr))]
        [XmlArrayItem("display_system_message", typeof(GameDisplaySystemMessage))]
        [XmlArrayItem("broadcast_message_to_party", typeof(GameBroadcastMessageToParty))]
        [XmlArrayItem("goto_alias", typeof(GameGotoAlias))]
        [XmlArrayItem("reset_hatepoints", typeof(GameResetHatePoints))]
        [XmlArrayItem("teleport_target_alias", typeof(GameTeleportTargetAlias))]
        [XmlArrayItem("teleport_target", typeof(GameTeleportTarget))]
        [XmlArrayItem("spawn_on_multi_target", typeof(GameSpawnOnMultiTarget))]
        [XmlArrayItem("give_abysspoint", typeof(GameGiveAbysspoint))]
        [XmlArrayItem("give_exp", typeof(GameGiveExp))]
        [XmlArrayItem("give_money", typeof(GameGiveMoney))]
        [XmlArrayItem("give_world_score", typeof(GameGiveWorldScore))]
        [XmlArrayItem("charge_limitedquest", typeof(GameChargeLimitedQuest))]
        [XmlArrayItem("control_door", typeof(GameControlDoor))]
        [XmlArrayItem("give_item_by_user_indicator", typeof(GameGiveItemByUserIndicator))]
        [XmlArrayItem("change_world_scene_status", typeof(GameChangeWorldSceneStatus))]
        [XmlArrayItem("reset_queued_actions", typeof(GameResetQueuedActions))]
        [XmlArrayItem("give_score", typeof(GameGiveScore))]
        [XmlArrayItem("give_item_by_obj_indicator", typeof(GameGiveItemByObjIndicator))]
        [XmlArrayItem("play_cutscene_by_user_indicator", typeof(GamePlayCutsceneByUserIndicator))]
        [XmlArrayItem("on_off_moving_collision", typeof(GameOnOffMovingCollision))]
        [XmlArrayItem("on_off_windpath", typeof(GameOnOffWindpath))]
        [XmlArrayItem("enable_area", typeof(GameEnableArea))]
        [XmlArrayItem("return_to_spawn_point", typeof(GameReturnToSpawnPoint))]
        [XmlArrayItem("close_dialog", typeof(GameCloseDialog))]
        [XmlArrayItem("shout_to_all", typeof(GameShoutToAll))]
        [XmlArrayItem("close_directportal", typeof(GameCloseDirectportal))]
        [XmlArrayItem("say", typeof(GameSay))]
        [XmlArrayItem("toggle_attackable_status_flag", typeof(GameToggleAttackableStatusFlag))]
        [XmlArrayItem("change_direction", typeof(GameChangeDirection))]
        #endregion
        public override List<AAction> Actions { get; set; }
        public override void PostDeserialize()
        {
            base.PostDeserialize();
        }
    }
}
