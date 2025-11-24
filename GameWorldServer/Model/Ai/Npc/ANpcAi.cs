using AiCore;
using AiCore.Enums;
using AiCore.Templates.Enums;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Services;
using MathCore;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GameWorldServer.Model.Ai.Npc
{
    public abstract class ANpcAi : ACreatureAi
    {
        #region Variables
        protected AiController m_controller;
        protected LinkedList<Action> m_queuedActions;
        protected object m_queuedActionsLock;

        protected int[] m_intVars;
        protected byte[] m_flagVars;
        protected MoveType m_moveType;
        protected ConcurrentDictionary<SpawnId, List<NpcObject>> m_spawns;
        protected Dictionary<SkillIndicator, byte> m_skillCounts;

        protected bool m_attackTargetAfterSpawn;
        #endregion
        #region Properties
        public NpcObject NpcOwner => (NpcObject)m_owner;
        public MoveType MoveType { get => m_moveType; set => m_moveType = value; }
        public bool AttackTargetAfterSpawn { get => m_attackTargetAfterSpawn; set => m_attackTargetAfterSpawn = value; }
        public abstract AttackIntention AttackIntention { get; }
        #endregion
        protected ANpcAi()
        {
            m_controller = new AiController();
            m_queuedActions = new LinkedList<Action>();
            m_queuedActionsLock = new object();
            m_state = CreatureAiState.Idle;
            m_moveType = MoveType.MovetypeNotSpecified;

            m_intVars = new int[Enum.GetNames(typeof(IntvarIndicator)).Length];
            m_flagVars = new byte[Enum.GetNames(typeof(FlagvarIndicator)).Length / 6];
            m_spawns = new ConcurrentDictionary<SpawnId, List<NpcObject>>();
            m_skillCounts = new Dictionary<SkillIndicator, byte>();
        }
        public virtual void DoNextAction()
        {
            m_controller.DoNextAction();
        }
        public void AddAction(Action<AiAction> action, EventActionCategory actionCategory = EventActionCategory.Planned, Action<AiAction> breakAction = null)
        {
            var aiAction = new AiAction();
            aiAction.MainAction = action;
            aiAction.BreakAction = breakAction;
            AddAction(aiAction, actionCategory);
        }
        public void AddAction(AiAction action, EventActionCategory actionCategory = EventActionCategory.Planned)
        {
            switch (actionCategory)
            {
                case EventActionCategory.Planned:
                    m_controller.AddAction(action);
                    break;
                case EventActionCategory.Direct:
                    m_controller.SetActualAction(action);
                    break;
                case EventActionCategory.Instant:
                    action.DoAction();
                    break;
            }
        }
        #region Actions
        public void ClearActionQueue()
        {
            m_controller.ClearActions();
        }
        public int GetIntVar(IntvarIndicator indicator) => m_intVars[(int)indicator];
        public void SetIntVar(IntvarIndicator indicator, int value) => m_intVars[(int)indicator] = value;
        public bool GetFlagVar(FlagvarIndicator indicator) => (m_flagVars[(int)indicator / 6] >> (int)indicator % 6 & 0x01) == 1;
        public bool SetFlagVar(FlagvarIndicator indicator, bool value)
        {
            bool oldValue = GetFlagVar(indicator);
            if (value)
            {
                m_flagVars[(int)indicator / 6] |= (byte)(0x01 << (int)indicator % 6);
            }
            else
            {
                m_flagVars[(int)indicator / 6] &= (byte)~(0x01 << (int)indicator % 6);
            }
            return oldValue != GetFlagVar(indicator);
        }

        public void SuccessAction(Delegate method)
        {
            if (m_controller.Action != null && m_controller.Action.MainAction.Method == method.Method)
            {
                m_controller.Action.Status = AiActionStatus.Success;
            }
        }
        public void FailedAction(Delegate method)
        {
            if (m_controller.Action != null && m_controller.Action.MainAction.Method == method.Method)
            {
                m_controller.Action.Status = AiActionStatus.Failed;
            }
        }

        public int GetSkillCount(SkillIndicator skill) => m_skillCounts.ContainsKey(skill) ? m_skillCounts[skill] : 0;
        protected void AddSpawn(SpawnId spawnId, IEnumerable<NpcObject> npcObjects, int lifeTimeSec = 0)
        {
            if (!m_spawns.ContainsKey(spawnId))
            {
                m_spawns.TryAdd(spawnId, new List<NpcObject>());
            }
            foreach (var npc in npcObjects)
            {
                npc.ObserverController.AddObserver(ActionObserver.CreateDespawnAction(() =>
                {
                    m_spawns[spawnId].Remove(npc);
                    if (m_spawns[spawnId].Count == 0)
                        m_spawns.TryRemove(spawnId, out _);
                }));
                m_spawns[spawnId].Add(npc);
            }
            if (lifeTimeSec > 0)
            {
                ThreadPoolManager.Schedule($"AI_Spawn_{spawnId}_{lifeTimeSec}_{m_owner.ObjectId}", () => RemoveSpawn(spawnId), lifeTimeSec * 1000);
            }
        }
        protected void RemoveSpawn(SpawnId spawnId)
        {
            if (m_spawns.ContainsKey(spawnId))
            {
                var npcs = m_spawns[spawnId];
                foreach (var npc in npcs)
                {
                    npc.Controller.Delete();
                }
                m_spawns[spawnId].Clear();
                m_spawns.TryRemove(spawnId, out _);
            }
        }
        public void SkillCountIncreases(SkillIndicator skill)
        {
            if (!m_skillCounts.ContainsKey(skill))
            {
                m_skillCounts.Add(skill, 1);
            }
            else
            {
                m_skillCounts[skill]++;
            }
        }
        public override void DespawnSelf() 
        {
            m_owner.Controller.Delete();
        }
        public override void AddBattleTimer(BTimerIndicator timerIndicator, int delay) 
        {
            NpcOwner.NpcAttackController.AddBattleTimer(timerIndicator, delay);
        }
        public override void SayToAll(string stringId)
        {
            NpcOwner.NpcController.SayToAllStr(stringId);
        }
        public override void Spawn(SpawnId spawnId, string npcName, byte numToSpawn, SpawnLocationType locationType, Vector3F pos, short dir = 0, short range = 0, int liveTime = 0, bool despawnAtAttackState = false, bool aerial = false, string pathName = null)
        {
            switch (locationType)
            {
                case SpawnLocationType.SpawnLocationRelative:
                    pos += m_owner.WorldPosition.Position;
                    break;
                case SpawnLocationType.SpawnLocationMyPoint:
                    pos = m_owner.WorldPosition.Position;
                    break;
                default:
                    break;
            }
            AddSpawn(spawnId, SpawnService.SpawnNpc(null, npcName, m_owner.WorldPosition.WorldId, pos, (byte)(dir / 3), m_owner.WorldPosition.InstanceId, pathName, numToSpawn, range, liveTime, aerial, despawnAtAttackState));
        }
        public override void GotoWaypoint(byte wayIndex, MoveType moveType)
        {
            m_moveType = moveType;
            SetState(CreatureAiState.GotoWayPoint);
            AiWalkService.StartWalking(this, wayIndex);
        }
        public override void GotoNextWaypoint(MoveType moveType = MoveType.MovetypeNotSpecified)
        {
            m_moveType = moveType;
            AiWalkService.GotoNextWayPoint(this);
        }
        public override void SetConditionSpawnVariable(string varName, int set, int modify)
        {
            m_owner.WorldPosition.LevelInstance.ChangeSpawnConditionVariable(varName, set);
        }
        public override void BroadcastMessage(AiEnv env, int messageType, string param1, string param2, string param3, short rangeAsMeter, TargetIndicator paramObj)
        {
            var msgEnv = AiEnv.OnMessageEvent(m_owner, new AiMessage(m_owner, messageType, param1, param2, param3, env.GetWho(paramObj)));
            m_owner.NearbyList.DoOnAllCreatures(c =>
            {
                if (rangeAsMeter == 0 || GameMathHelper.IsInRange(m_owner, c, rangeAsMeter))
                {
                    c.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Message, msgEnv);
                }
            });
        }
        public override void Despawn(SpawnId spawnId)
        {
            RemoveSpawn(spawnId);
        }
        public override void FleeFrom(AiEnv env, TargetIndicator indicator, int sec, bool pushState)
        {
            var target = env.GetWho(indicator);
            SetState(CreatureAiState.Flee);
            m_owner.CreatureController.FleeFrom(target);
        }
        public override void SpawnOnTarget(AiEnv env, TargetIndicator indicator, SpawnId spawnId, string npcName, byte numToSpawn, short range, int liveTime, bool despawnAtAttackState, int validDistance, bool attackTargetAfterSpawn, int hatePointsToAdd)
        {
            var target = env.GetWho(indicator);
            if (target != null)
            {
                if (validDistance == 0 || GameMathHelper.IsInRange(m_owner, target, validDistance))
                {
                    var npcs = SpawnService.SpawnNpc(null, npcName, m_owner.WorldPosition.WorldId, target.WorldPosition.Position, target.WorldPosition.Heading, m_owner.WorldPosition.InstanceId, null, numToSpawn, range, liveTime, false, despawnAtAttackState, attackTargetAfterSpawn, target, hatePointsToAdd);
                    AddSpawn(spawnId, npcs);
                }
            }
        }
        public override void SwitchTargetByAttackerIndicator(AiEnv env, AttackerIndicator attackerIndicator, int percentToAdd, int pointsToAdd, bool restrictedRange)
        {
            var target = env.GetAttacker(attackerIndicator);
            if (target != null)
            {
                if (restrictedRange && !GameMathHelper.IsInRange(m_owner, target, 15)) return;
                m_owner.Controller.ChangeTarget(target);
                if (percentToAdd != 0)
                    m_owner.AttackController.AddHatePoint(target, (int)(m_owner.AttackController.GetHating(target) * (percentToAdd / 100f)));
                if (pointsToAdd != 0)
                    m_owner.AttackController.AddHatePoint(target, pointsToAdd);
            }
        }
        public override void AddHatePoint(AiEnv env, TargetIndicator indicator, int pointToAdd)
        {
            var target = env.GetWho(indicator);
            if (target != null)
            {
                m_owner.AttackController.AddHatePoint(target, pointToAdd);
            }
        }
        public override void SwitchTarget(AiEnv env, TargetIndicator indicator, int? percentToAdd, int? pointToAdd)
        {
            var target = env.GetWho(indicator);
            if (target != null)
            {
                m_owner.Controller.ChangeTarget(target);
                if (percentToAdd.HasValue)
                {
                    m_owner.AttackController.AddHatePoint(target, (int)(m_owner.AttackController.GetHating(target) * percentToAdd.Value / 100f));
                }
                if (pointToAdd.HasValue)
                {
                    m_owner.AttackController.AddHatePoint(target, pointToAdd.Value);
                }
            }
        }
        public override void SetIdleTimer(int delay)
        {
            m_owner.MoveController.StayIdle(delay);
        }
        public override void SwitchTargetByClassIndicator(AiEnv env, ClassIndicator classIndicator, int? percentToAdd, int? pointToAdd, bool restrictedRange)
        {
            foreach (var attacker in m_owner.AttackController.AggroPlayers)
            {
                if (env.IsUserClass(classIndicator, attacker.PlayerClass))
                {
                    if (restrictedRange && !GameMathHelper.IsInRange(m_owner, attacker, 15)) return;
                    m_owner.Controller.ChangeTarget(attacker);
                    if (percentToAdd.HasValue)
                    {
                        m_owner.AttackController.AddHatePoint(attacker, (int)(m_owner.AttackController.GetHating(attacker) * percentToAdd / 100f));
                    }
                    if (pointToAdd.HasValue)
                    {
                        m_owner.AttackController.AddHatePoint(attacker, pointToAdd.Value);
                    }
                    break;
                }
            }
        }
        public override void SendMessage(AiEnv env, TargetIndicator indicator, int messageType, string param1, string param2, string param3, TargetIndicator paramObj)
        {
            var target = env.GetWho(indicator);
            var msgTarget = env.GetWho(paramObj);
            if (target is ACreatureObject && msgTarget is ACreatureObject)
            {
                target.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Message, AiEnv.OnMessageEvent(target, new AiMessage(m_owner, messageType, param1, param2, param3, msgTarget)));
            }
        }
        public override void SpawnOnTargetByAttackerIndicator(AiEnv env, AttackerIndicator indicator, SpawnId spawnId, string npcName, byte numToSpawn, short range, int liveTime, bool despawnAtAttackState, int validDistance, bool attackTargetAfterSpawn, int hatePointsToAdd)
        {
            var target = env.GetAttacker(indicator);
            if (target != null)
            {
                if (validDistance == 0 || GameMathHelper.IsInRange(m_owner, target, validDistance))
                {
                    var npcs = SpawnService.SpawnNpc(null, npcName, m_owner.WorldPosition.WorldId, target.WorldPosition.Position, target.WorldPosition.Heading, m_owner.WorldPosition.InstanceId, null, numToSpawn, range, liveTime, false, despawnAtAttackState, attackTargetAfterSpawn, target, hatePointsToAdd);
                    AddSpawn(spawnId, npcs);
                }
            }
        }
        public override void RandomMove(int timeToMove)
        {
 
        }
        public override void SendSystemMsg(string stinrId)
        {
            NpcOwner.NpcController.SayToAllStr(stinrId, ChatType.System);
        }
        public override void SayToAllStr(string stringId)
        {
            NpcOwner.NpcController.SayToAllStr(stringId);
        }
        public override void DisplaySystemMessage(string stringId, string areaName, string param1, string param2, string param3)
        {
            NpcOwner.NpcController.SayToAllStr(stringId, ChatType.Normal, 0, 50, param1, param2, param3);
        }
        public override void BroadcastMessageToParty(AiEnv env, int messageType, string param1, string param2, string param3, TargetIndicator paramObj)
        {
            if (NpcOwner.Party != null)
            {
                var msgEnv = AiEnv.OnMessageEvent(m_owner, new AiMessage(m_owner, messageType, param1, param2, param3, env.GetWho(paramObj)));
                NpcOwner.Party.DoOnAllMember(n => n.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Message, msgEnv));
            }
        }
        public override void GotoAlias(string aliasName, MoveType moveType)
        {
            aliasName = Utility.Normalize(aliasName);
            var world = DataManager.Instance.WorldTemplates[m_owner.WorldPosition.WorldId];
            if (!world.LocationAliasList.ContainsKey(Utility.Normalize(aliasName)))
            {
                world = null;
                foreach (var worldTemplate in DataManager.Instance.WorldTemplates.Values)
                {
                    if (worldTemplate.LocationAliasList.ContainsKey(aliasName))
                    {
                        world = worldTemplate;
                        break;
                    }
                }
            }

            if (world?.LocationAliasList.ContainsKey(aliasName) ?? false)
            {
                var alias = world.LocationAliasList[aliasName];
                m_moveType = moveType;
                NpcOwner.NpcMoveController.MoveToPoint(alias.Points[0].Position);
            }
        }
        public override void ResetHatePoints(bool isExceptMostHating, bool volatileHatepointOnly)
        {
            var aggroCreatures = m_owner.AttackController.AggroCreatures;
            foreach (var creature in aggroCreatures)
            {
                if (creature == m_owner.AttackController.MostHated && isExceptMostHating) continue;
                m_owner.AttackController.StopHating(creature, false);
            }
        }
        public override void TeleportTargetAlias(AiEnv env, TargetIndicator indicator, string alias, bool showFx)
        {
            var target = env.GetWho(indicator);
            if (target is PlayerObject)
                TeleportService.TeleportToAlias(target as PlayerObject, Utility.Normalize(alias), m_owner.WorldPosition.WorldId, showFx);
        }
        public override void TeleportTarget(AiEnv env, TargetIndicator indicator, Vector3F pos, short dir, bool showFx)
        {
            var target = env.GetWho(indicator);
            if (target != null && target is PlayerObject)
            {
                TeleportService.TeleportTo(target as PlayerObject, m_owner.WorldPosition.WorldId, pos, (byte)(dir / 3), m_owner.WorldPosition.InstanceId, showFx);
            }
        }
        public override void SpawnOnMultiTarget(SpawnId spawnId, string npcName, byte numToSpawn, short range, int liveTime, bool despawnAtAttackState, OrderIndicator orderIndicator, int validDistance, bool attackTargetAfterSpawn, int hatePointsToAdd)
        {
 
        }
        public override void GiveAbysspoint()
        {
 
        }
        public override void GiveExp()
        {
 
        }
        public override void GiveMoney()
        {
 
        }
        public override void GiveWorldScore()
        {
 
        }
        public override void ChargeLimitedQuest()
        {
 
        }
        public override void ControlDoor(short id, byte method)
        {
            var door = m_owner.WorldPosition.LevelInstance.Doors.ContainsKey(id) ? m_owner.WorldPosition.LevelInstance.Doors[id] : null;
            switch (method)
            {
                case 0:
                    door.DoorController.Close();
                    break;
                case 1:
                    door.DoorController.Open();
                    break;
                case 2:
                    break;
                default:
                    break;
            }
        }
        public override void GiveItemByUserIndicator()
        {
 
        }
        public override void ChangeWorldSceneStatus()
        {
 
        }
        public override void ResetQueuedActions()
        {
 
        }
        public override void GiveScore()
        {
 
        }
        public override void GiveItemByObjIndicator()
        {
 
        }
        public override void PlayCutsceneByUserIndicator(AiEnv env, UserIndicator target, short cutsceneId, int questId, PlayTargetIndicator targetIndicator, string teleportAlias)
        {
 
        }
        public override void OnOffMovingCollision()
        {
 
        }
        public override void OnOffWindpath()
        {
 
        }
        public override void EnableArea()
        {
 
        }
        public override void ReturnToSpawnPoint()
        {
            NpcOwner.NpcMoveController.MoveToSpawnPoint();
        }
        public override void CloseDialog(AiEnv env, UserIndicator user)
        {
            var target = env.GetUser(user);
            if (target != null)
                target.ShowHtmlPage(0);
        }
        public override void ShoutToAll(string stringId)
        {
 
        }
        public override void CloseDirectportal()
        {
 
        }
        public override void Say(AiEnv env, UserIndicator user, string stringId)
        {
 
        }
        public override void ToggleAttackableStatusFlag()
        {
 
        }
        public override void ChangeDirection(byte dir)
        {
            NpcOwner.NpcController.ChangeDir(dir);
        }
        #endregion
    }
}
