using Common.Helpers;
using Common.Models.Primitives;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Config.Model;
using GameWorldServer.Data;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Abyss;
using GameWorldServer.Model.AionObject.Teams.Factories;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Static;
using GameWorldServer.Model.AionObject.VisibleObjects.Static.Door.Factories;
using GameWorldServer.Model.World.Templates.Spawns;
using GameWorldServer.World.Level;
using MathCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.World.Services
{
    public sealed class SpawnService : Singleton<SpawnService>
    {
        #region Variables
        readonly Dictionary<string, HashSet<VisibleObject>> m_spawns;
        readonly HashSet<SpawnConditionInfoList> m_hourConditionInfos;
        readonly HashSet<SpawnConditionInfoList> m_dayConditionInfos;
        readonly HashSet<SpawnConditionInfoList> m_monthConditionInfos;
        #endregion

        public SpawnService()
        {
            m_spawns = new Dictionary<string, HashSet<VisibleObject>>();
            m_hourConditionInfos = new HashSet<SpawnConditionInfoList>();
            m_dayConditionInfos = new HashSet<SpawnConditionInfoList>();
            m_monthConditionInfos = new HashSet<SpawnConditionInfoList>();
        }
        public VisibleObject GetObject(int npcId)//TODO
        {
            foreach (var item in m_spawns)
            {
                foreach (var territoryNpc in item.Value)
                {
                    if (territoryNpc.ModelId == npcId)
                    {
                        return territoryNpc;
                    }
                }
            }
            return null;
        }
        public IEnumerable<VisibleObject> GetObjects(int npcId)
        {
            List<VisibleObject> result = new List<VisibleObject>();
            foreach (var item in m_spawns)
            {
                foreach (var territoryNpc in item.Value)
                {
                    if (territoryNpc.ModelId == npcId)
                    {
                        result.Add(territoryNpc);
                    }
                }
            }
            return result;
        }
        #region Spawns
        public static void SpawnLevelInstance(LevelInstance instance)
        {
            if (!DataManager.Instance.WorldTemplates.Contains(instance.WorldId)) return;

            var spawn = DataManager.Instance.WorldTemplates[instance.WorldId];

            if (spawn.NpcSpawns != null)
            {
                foreach (var territory in spawn.NpcSpawns.Territories)
                {
                    SpawnTerritory(instance, territory);
                }
            }
            if (spawn.HarvestSpawns != null)
            {
                foreach (var territory in spawn.HarvestSpawns.Territories)
                {
                    SpawnTerritory(instance, territory);
                }
            }
            if (spawn.ObjectSpawns != null)
            {
                foreach (var objectSpawn in spawn.ObjectSpawns)
                {
                    SpawnObject(instance, objectSpawn);
                }
            }
            Log.Info($"Initialized World spawn channel {instance.Id}: {spawn.NpcSpawns?.Territories.Count ?? 0 + spawn.HarvestSpawns?.Territories.Count ?? 0}");
        }
        public static void SpawnTerritory(LevelInstance instance, TerritorySpawn territory)
        {
            territory.LevelInstance = instance;
            if (territory.NpcInfos != null)
            {
                bool isSuccess = false;
                foreach (var info in territory.NpcInfos)
                {
                    foreach (var npcInfo in info.Infos)
                    {
                        SpawnNpcInfo(instance, npcInfo);
                    }
                    isSuccess = false;
                    foreach (var partyInfo in info.PartyInfos)
                    {
                        if (partyInfo.SelectProb == -1 || partyInfo.SelectProb > Utility.Random.Next(10000))
                        {
                            isSuccess = true;
                            SpawnPartyNpcInfo(instance, partyInfo);
                            break;
                        }
                    }
                }
            }
            if (territory.ConditionInfos != null)
            {
                SpawnConditions(instance, territory);
            }
            if (territory.SourceInfos != null)
            {
                foreach (var info in territory.SourceInfos)
                {
                    foreach (var sourceInfo in info.Infos)
                    {
                        SpawnSourceInfo(instance, sourceInfo);
                    }
                }
            }
            if (territory.SpawnGroups != null)
            {
                foreach (var group in territory.SpawnGroups)
                {
                    SpawnGroup(instance, territory, group);
                }
            }
        }
        public static void SpawnConditions(LevelInstance instance, TerritorySpawn territory)
        {
            if (territory.ConditionInfos != null)
            {
                foreach (var info in territory.ConditionInfos.Infos)
                {
                    foreach (var group in info.SpawnGroups)
                    {
                        SpawnGroup(instance, territory, group);
                    }
                }
            }
        }
        public static void SpawnGroup(LevelInstance instance, TerritorySpawn territory, SpawnGroupList spawnGroupList)
        {
            #region Abyss check
            AbyssInfo abyssInfo = null;
            if (territory.AbyssInfos != null && instance.AbyssInfos.ContainsKey(territory.AbyssInfos.AbyssId))
            {
                abyssInfo = instance.AbyssInfos[territory.AbyssInfos.AbyssId];
            }
            if (spawnGroupList.AbyssRelatedRace != Race.All)
            {
                if (abyssInfo != null)
                {
                    if (spawnGroupList.AbyssRelatedRace != abyssInfo.Race) return;
                }
                else return;
            }
            if (spawnGroupList.OwnerGrade != null)
            {
                if (abyssInfo != null)
                {
                    if (spawnGroupList.OwnerGrade.Start != -1 && spawnGroupList.OwnerGrade.Start < abyssInfo.Grade)
                        return;
                    if (spawnGroupList.OwnerGrade.End != -1 && spawnGroupList.OwnerGrade.End > abyssInfo.Grade)
                        return;
                }
                else return;
            }
            #endregion

            #region Condition check
            if (territory.ConditionInfos != null)
            {
                foreach (var info in territory.ConditionInfos.Infos)
                {
                    if (!Instance.m_hourConditionInfos.Contains(territory.ConditionInfos) && info.ConditionParam.StartTime != -1 || info.ConditionParam.EndTime != -1)
                    {
                        Instance.m_hourConditionInfos.Add(territory.ConditionInfos);
                    }
                    if (!Instance.m_dayConditionInfos.Contains(territory.ConditionInfos) && info.ConditionParam.StartDay != -1 || info.ConditionParam.EndDay != -1)
                    {
                        Instance.m_dayConditionInfos.Add(territory.ConditionInfos);
                    }
                    if (!Instance.m_monthConditionInfos.Contains(territory.ConditionInfos) && info.ConditionParam.StartMonth != -1 || info.ConditionParam.EndMonth != -1)
                    {
                        Instance.m_monthConditionInfos.Add(territory.ConditionInfos);
                    }
                    var variables = new Dictionary<string, int>();
                    foreach (var item in info.ConditionParam.VariableNames)
                    {
                        if (instance.ContainsSpawnConditionVariable(item))
                            variables.Add(item, instance.GetSpawnConditionVariable(item));
                    }
                    if (!info.ConditionParam.Validation(variables))
                    {
                        return;
                    }
                }
            }
            #endregion

            foreach (var infos in spawnGroupList.SpawnGroupInfos)
            {
                if (infos.SelectProb <= Utility.Random.Next(10000))
                {
                    bool isSuccess = false;
                    foreach (var npcInfo in infos.NpcInfos.Infos)
                    {
                        if (npcInfo.SelectProb > Utility.Random.Next(10000))
                        {
                            isSuccess = true;
                            SpawnNpcInfo(instance, npcInfo, abyssInfo);
                            break;
                        }
                    }
                    if (!isSuccess)
                    {
                        var npcInfo = infos.NpcInfos.Infos.Where(n => n.Default).SingleOrDefault();
                        if (npcInfo != default)
                        {
                            SpawnNpcInfo(instance, npcInfo, abyssInfo);
                        }
                    }
                }
            }
        }
        public static void SpawnNpcInfo(LevelInstance instance, SpawnLocation npcInfo, AbyssInfo abyssInfo = null)
        {
            if (abyssInfo != null && abyssInfo.ContainsTerritory(npcInfo.Territory.Name)) return;

            #region Abyss check
            if (abyssInfo == null)
            {
                if (npcInfo.Territory.AbyssInfos != null && instance.AbyssInfos.ContainsKey(npcInfo.Territory.AbyssInfos.AbyssId))
                {
                    abyssInfo = instance.AbyssInfos[npcInfo.Territory.AbyssInfos.AbyssId];
                }
            }
            if (npcInfo.AbyssRelatedRace != Race.All)
            {
                if (abyssInfo != null)
                {
                    if (npcInfo.AbyssRelatedRace != abyssInfo.Race) return;
                }
                else return;
            }
            if (npcInfo.OwnerGrade != null)
            {
                if (abyssInfo != null)
                {
                    if (npcInfo.OwnerGrade.Start != -1 && npcInfo.OwnerGrade.Start < abyssInfo.Grade)
                        return;
                    if (npcInfo.OwnerGrade.End != -1 && npcInfo.OwnerGrade.End > abyssInfo.Grade)
                        return;
                }
                else return;
            }
            #endregion

            if (npcInfo.VisibleObjects != null && npcInfo.VisibleObjects.Count > 0)
            {
                if (npcInfo.VisibleObjects.All(v => !v.WorldPosition.Spawned))
                {
                    foreach (var visibleObject in npcInfo.VisibleObjects)
                    {
                        RespawnNpc(visibleObject as NpcObject);
                    }
                }
                return;
            }

            BitSet posIds = npcInfo.Territory.LockedPosition;
            int id = 0, c = 0;
            for (int i = 0; i < npcInfo.Count; i++)
            {
                c = 0;
                do
                {
                    if (posIds.Length == npcInfo.Territory.PointsInfos.Points.Length) return;
                    id = Utility.Random.Next(npcInfo.Territory.PointsInfos.Points.Length);
                    if (c >= npcInfo.Territory.PointsInfos.Points.Length)
                    {
                        id = posIds.NextClearBit(0);
                        break;
                    }
                    c++;
                } while (posIds.Get(id));

                posIds.Set(id);

                Vector3F pos = npcInfo.Territory.PointsInfos.Points[id].Position;
                if (WorldConfig.Instance.CheckSurfaceZ && !npcInfo.Territory.AerialSpawn)
                {
                    pos.Z = instance.WorldMapParent.WorldMapGeo.GetZ(pos.X, pos.Y, pos.Z, npcInfo.Territory.PointsInfos.CheckSurfaceZ, instance.Id);
                }

                NpcObject npc = NpcFactory.CreateNpc(Utility.Normalize(npcInfo.Name), pos, npcInfo.WayPointNames?[0] ?? null, npcInfo.EditorId, null, abyssInfo);

                if (npc == null)
                {
                    Log.Warn($"Not found npc: {npcInfo.Name}");
                    return;
                }

                abyssInfo?.AddNpc(npc as AbyssNpcObject, npcInfo.Territory.Name);

                npcInfo.VisibleObjects.Add(npc);

                WorldService.Instance.SetPosition(npc, instance.WorldId, pos, (byte)(npc.NpcTemplate.InitState == CreatureState.Sit_Chair ? GameMathHelper.DegreeToHeading(npcInfo.Dir) + 180 : GameMathHelper.DegreeToHeading(npcInfo.Dir)), instance.Id);
                if (WorldService.Instance.StoreObject(npc))
                    WorldService.Instance.Spawn(npc);
            }
        }
        public static void SpawnSourceInfo(LevelInstance instance, SpawnLocation npcInfo)
        {
            if (npcInfo.VisibleObjects != null && npcInfo.VisibleObjects.Count > 0)
            {
                if (npcInfo.VisibleObjects.All(v => !v.WorldPosition.Spawned))
                {
                    foreach (var visibleObject in npcInfo.VisibleObjects)
                    {
                        RespawnNpc(visibleObject as NpcObject);
                    }
                }
                return;
            }
            for (int i = 0; i < npcInfo.Count; i++)
            {
                Vector3F pos = npcInfo.Territory.PointsInfos.Points[i >= npcInfo.Territory.PointsInfos.Points.Length ? 0 : i].Position;
                if (WorldConfig.Instance.CheckSurfaceZ && !npcInfo.Territory.AerialSpawn)
                {
                    pos.Z = instance.WorldMapParent.WorldMapGeo.GetZ(pos.X, pos.Y, pos.Z, npcInfo.Territory.PointsInfos.CheckSurfaceZ, instance.Id);
                }

                ASourceObject source = SourceFactory.CreateSource(Utility.Normalize(npcInfo.Name), pos, npcInfo.EditorId);

                if (source == null)
                {
                    Log.Warn($"Not found source: {npcInfo.Name}");
                    return;
                }

                npcInfo.VisibleObjects.Add(source);

                WorldService.Instance.SetPosition(source, instance.WorldId, pos, GameMathHelper.DegreeToHeading(npcInfo.Dir), instance.Id);
                if (WorldService.Instance.StoreObject(source))
                    WorldService.Instance.Spawn(source);
            }
        }
        public static void SpawnPartyNpcInfo(LevelInstance instance, PartyNpcSpawnPoint partyNpcSpawn, AbyssInfo abyssInfo = null)
        {
            if (partyNpcSpawn.VisibleObjects != null && partyNpcSpawn.VisibleObjects.Count > 0)
            {
                if (partyNpcSpawn.VisibleObjects.All(v => !v.WorldPosition.Spawned))
                {
                    foreach (var visibleObject in partyNpcSpawn.VisibleObjects)
                    {
                        RespawnNpc(visibleObject as NpcObject);
                    }
                }
                return;
            }

            var party = TeamFactory.CreateNpcParty(partyNpcSpawn.Name);
            NpcObject npc;
            for (int j = 0; j < partyNpcSpawn.InitialSpawnCount; j++)
            {
                foreach (var memberLoc in partyNpcSpawn.MembersInfos)
                {
                    for (int i = 0; i < memberLoc.Count; i++)
                    {
                        Vector3F pos = memberLoc.PositionV;

                        if (pos == Vector3F.Zero)
                        {
                            pos = partyNpcSpawn.Territory.PointsInfos.Points[i >= partyNpcSpawn.Territory.PointsInfos.Points.Length ? 0 : i].Position;
                        }

                        if (partyNpcSpawn.IdleLiveRange != 0)
                        {
                            pos.X += MathF.Cos((float)Utility.Random.NextDouble()) * partyNpcSpawn.IdleLiveRange;
                            pos.Y += MathF.Sin((float)Utility.Random.NextDouble()) * partyNpcSpawn.IdleLiveRange;
                        }

                        if (abyssInfo != null && abyssInfo.ContainsTerritory(partyNpcSpawn.Territory.Name)) return;

                        if (memberLoc.OffsetV != Vector3F.Zero)
                        {
                            pos.X += memberLoc.OffsetX;
                            pos.Y += memberLoc.OffsetY;
                            pos.Z += memberLoc.OffsetZ;
                        }

                        if (WorldConfig.Instance.CheckSurfaceZ && !partyNpcSpawn.Territory.AerialSpawn)
                        {
                            pos.Z = instance.WorldMapParent.WorldMapGeo.GetZ(pos.X, pos.Y, pos.Z, partyNpcSpawn.Territory.PointsInfos.CheckSurfaceZ, instance.Id);
                        }

                        npc = NpcFactory.CreatePartyNpc(partyNpcSpawn.Name, partyNpcSpawn, memberLoc, pos, null, abyssInfo);
                        if (npc != null)
                        {
                            partyNpcSpawn.VisibleObjects.Add(npc);

                            party.AddMember(new NpcTeamMember(npc));

                            WorldService.Instance.SetPosition(npc, instance.WorldId, pos, (byte)(npc.NpcTemplate.InitState == CreatureState.Sit_Chair ? GameMathHelper.DegreeToHeading(partyNpcSpawn.Dir) + 180 : GameMathHelper.DegreeToHeading(partyNpcSpawn.Dir)), instance.Id);
                            if (WorldService.Instance.StoreObject(npc))
                                WorldService.Instance.Spawn(npc);
                        }
                    }
                }
            }
        }
        public static void SpawnObject(LevelInstance instance, ObjectSpawnInfo objectSpawn)
        {
            AStaticObject staticObject = null;
            Vector3F pos = new Vector3F(objectSpawn.Pos_X, objectSpawn.Pos_Y, objectSpawn.Pos_Z);
            if (objectSpawn.Name == "door")
                staticObject = DoorFactory.CreateDoor(objectSpawn);

            if (staticObject != null)
            {
                WorldService.Instance.SetPosition(staticObject, instance.WorldId, pos, 0, instance.Id);
                if (WorldService.Instance.StoreObject(staticObject))
                    WorldService.Instance.Spawn(staticObject);
            }
        }
        public static ICollection<NpcObject> SpawnNpc(PlayerObject master, string npcName, int worldId, Vector3F pos, short dir = 0, uint instanceId = 0, string pathName = null, byte count = 1, short spawnRange = 0, int liveTime = 0, bool isAerialSpawn = false, bool despawnAtAttackState = false, bool attackTargetAfterSpawn = false, ACreatureObject target = null, int addHatePoint = 0)
        {
            List<NpcObject> npcs = new List<NpcObject>();

            NpcObject npc;
            for (int i = 0; i < count; i++)
            {
                if (spawnRange != 0)
                {
                    pos.X += MathF.Cos((float)Utility.Random.NextDouble()) * spawnRange;
                    pos.Y += MathF.Sin((float)Utility.Random.NextDouble()) * spawnRange;
                }
                if (WorldConfig.Instance.CheckSurfaceZ && !isAerialSpawn)
                {
                    pos.Z = WorldService.Instance.WorldMaps[worldId].WorldMapGeo.GetZ(pos.X, pos.Y, pos.Z, -1, instanceId);
                }
                npc = NpcFactory.CreateNpc(npcName, pos, pathName, 0, master);
                if (npc != null)
                {
                    if (despawnAtAttackState)
                    {
                        npc.ObserverController.AddObserver(ActionObserver.CreateAttackedAction((attacker) => npc.Controller.Delete()));
                    }
                    if (attackTargetAfterSpawn)
                    {
                        npc.NpcController.NpcAi.AttackTargetAfterSpawn = attackTargetAfterSpawn;
                    }
                    if (target != null && addHatePoint != 0)
                    {
                        npc.AttackController.AddHatePoint(target, addHatePoint);
                    }
                    WorldService.Instance.SetPosition(npc, worldId, pos, (byte)(npc.NpcTemplate.InitState == CreatureState.Sit_Chair ? GameMathHelper.DegreeToHeading(dir) + 180 : GameMathHelper.DegreeToHeading(dir)), instanceId);
                    if (WorldService.Instance.StoreObject(npc))
                        WorldService.Instance.Spawn(npc);
                    if (liveTime > 0)
                        npc.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer npc {npc.ObjectId} {npc.Name}", () =>
                        {
                            if (npc?.WorldPosition.Spawned ?? false) npc.Controller.Delete();
                        }, liveTime * 1000));
                    npcs.Add(npc);
                }
            }

            return npcs;
        }
        public static NpcObject SpawnPostman(PlayerObject master)
        {
            float rad = MathHelper.DegreeToRadian(GameMathHelper.HeadingToDegree(master.WorldPosition.Heading));
            var result = WorldService.Instance.Collisions(master, new Vector3F(master.WorldPosition.X + MathF.Cos(rad) * 5, master.WorldPosition.Y + MathF.Cos(rad) * 5, master.WorldPosition.Z), false);//TODO
            var postman = NpcFactory.CreateNpc(master.Race == Race.PcLight ? 798100 : 798101, result.ClosestCollision.ContactPoint, null, 0, master);
            var position = master.WorldPosition.Position;
            position.X -= 2;
            WorldService.Instance.SetPosition(postman, master.WorldPosition.WorldId, position, master.WorldPosition.Heading, master.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(postman))
                WorldService.Instance.Spawn(postman);

            postman.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer postman {postman.ObjectId} {postman.Master.Name}", () =>
            {
                if (postman?.WorldPosition.Spawned ?? false) postman.Controller.Delete();
            }, 60 * 10 * 1000));

            return postman;
        }
        public static SummonObject SpawnSummonNpc(PlayerObject player, string npcName, ushort skillId, ushort skillLevel, int time)
        {
            var summon = SummonFactory.CreateSummon(npcName, player, time);
            if (summon == null) return null;
            var position = player.WorldPosition.Position;
            position.X -= 2;
            WorldService.Instance.SetPosition(summon, player.WorldPosition.WorldId, position, player.WorldPosition.Heading, player.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(summon))
                WorldService.Instance.Spawn(summon);

            if (time > 0)
                summon.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer summon {summon.ObjectId} {summon.Master.Name}", () =>
                {
                    if (summon?.WorldPosition.Spawned ?? false) SummonService.DoMode(SummonMode.Release, summon, 0, UnsummonType.Unspecifid);
                }, time * 1000));

            return summon;
        }
        public static HomingObject SpawnHomingNpc(ACreatureObject creator, string npcName, byte lvl, byte attackCount, int time = 0)
        {
            var homing = NpcFactory.CreateHoming(npcName, creator, lvl, attackCount);
            if (homing == null) return null;
            WorldService.Instance.SetPosition(homing, creator.WorldPosition.WorldId, GameMathHelper.GetRandomPointInRange(creator.WorldPosition.Position, 5), creator.WorldPosition.Heading, creator.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(homing))
                WorldService.Instance.Spawn(homing);

            if (time > 0)
                homing.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer homing {homing.ObjectId} {homing.Creator.Name}", () =>
                {
                    if (homing?.WorldPosition.Spawned ?? false) homing.Controller.Delete();
                }, time * 1000));

            return homing;
        }
        public static TrapObject SpawnTrapNpc(ACreatureObject creator, string npcName, Vector3F pos, int time = 0)
        {
            var trap = NpcFactory.CreateTrap(npcName, creator, pos);
            if (trap == null) return null;
            WorldService.Instance.SetPosition(trap, creator.WorldPosition.WorldId, pos, creator.WorldPosition.Heading, creator.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(trap))
                WorldService.Instance.Spawn(trap);

            if (time > 0)
                trap.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer trap {trap.ObjectId} {trap.Creator.Name}", () =>
                {
                    if (trap?.WorldPosition.Spawned ?? false) trap.Controller.Delete();
                }, time * 1000));

            return trap;
        }
        public static SkillAreaObject SpawnSkillAreaNpc(ACreatureObject creator, string npcName, Vector3F pos, int time = 0)
        {
            var skillArea = NpcFactory.CreateSkillArea(npcName, creator, pos);
            if (skillArea == null) return null;
            WorldService.Instance.SetPosition(skillArea, creator.WorldPosition.WorldId, pos, creator.WorldPosition.Heading, creator.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(skillArea))
                WorldService.Instance.Spawn(skillArea);

            if (time > 0)
                skillArea.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer skill area {skillArea.ObjectId} {skillArea.Creator.Name}", () =>
                {
                    if (skillArea?.WorldPosition.Spawned ?? false) skillArea.Controller.Delete();
                }, time * 1000));

            return skillArea;
        }
        public static TotemObject SpawnTotemNpc(ACreatureObject creator, string npcName, Vector3F pos, int time = 0)
        {
            var totem = NpcFactory.CreateTotem(npcName, creator, pos);
            if (totem == null) return null;
            WorldService.Instance.SetPosition(totem, creator.WorldPosition.WorldId, pos, creator.WorldPosition.Heading, creator.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(totem))
                WorldService.Instance.Spawn(totem);

            if (time > 0)
                totem.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer totem {totem.ObjectId} {totem.Creator.Name}", () =>
                {
                    if (totem?.WorldPosition.Spawned ?? false) totem.Controller.Delete();
                }, time * 1000));

            return totem;
        }
        public static ServantObject SpawnServantNpc(ACreatureObject creator, string npcName, Vector3F pos, int time = 0)
        {
            var servant = NpcFactory.CreateServant(npcName, creator, pos);
            if (servant == null) return null;
            WorldService.Instance.SetPosition(servant, creator.WorldPosition.WorldId, pos, creator.WorldPosition.Heading, creator.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(servant))
                WorldService.Instance.Spawn(servant);

            if (time > 0)
                servant.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer servant {servant.ObjectId} {servant.Creator.Name}", () =>
                {
                    if (servant?.WorldPosition.Spawned ?? false) servant.Controller.Delete();
                }, time * 1000));

            return servant;
        }
        public static GroupGateObject SpawnGroupGateNpc(ACreatureObject creator, string npcName, Vector3F pos, int time = 0)
        {
            var groupGate = NpcFactory.CreateGroupGate(npcName, creator, pos);
            if (groupGate == null) return null;
            WorldService.Instance.SetPosition(groupGate, creator.WorldPosition.WorldId, pos, creator.WorldPosition.Heading, creator.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(groupGate))
                WorldService.Instance.Spawn(groupGate);

            if (time > 0)
                groupGate.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn timer group gate {groupGate.ObjectId} {groupGate.Creator.Name}", () =>
                {
                    if (groupGate?.WorldPosition.Spawned ?? false) groupGate.Controller.Delete();
                }, time * 1000));

            return groupGate;
        }
        public static PetObject SpawnPet(PlayerObject master, PetObject pet)
        {
            if (pet == null) return null;
            WorldService.Instance.SetPosition(pet, master.WorldPosition.WorldId, master.WorldPosition.Position - (Vector3F.XAxis * 2), master.WorldPosition.Heading, master.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(pet))
                WorldService.Instance.Spawn(pet);
            return pet;
        }
        #endregion
        public static void RespawnNpc(NpcObject npc)
        {
            WorldService.Instance.SetPosition(npc, npc.WorldPosition.WorldId, npc.SpawnLocation.PositionV, (byte)(npc.NpcTemplate.InitState == CreatureState.Sit_Chair ? GameMathHelper.DegreeToHeading(npc.SpawnLocation.Dir) + 180 : GameMathHelper.DegreeToHeading(npc.SpawnLocation.Dir)), npc.WorldPosition.InstanceId);
            if (WorldService.Instance.StoreObject(npc))
                WorldService.Instance.Spawn(npc);
        }
        public void CheckHourConditions()
        {
            CheckTimeConditions(m_hourConditionInfos);
        }
        public void CheckDayConditions()
        {
            CheckTimeConditions(m_dayConditionInfos);
        }
        public void CheckMonthConditions()
        {
            CheckTimeConditions(m_monthConditionInfos);
        }
        public void CheckTerritoryConditions(TerritorySpawn territory)
        {
            if (territory.ConditionInfos != null)
            {
                CheckConditions(territory, territory.ConditionInfos.Infos);
            }
        }
        void CheckTimeConditions(HashSet<SpawnConditionInfoList> spawnConditionInfos)
        {
            foreach (var conditionInfo in spawnConditionInfos)
            {
                CheckConditions(conditionInfo.Territory, conditionInfo.Infos);
            }
        }
        void CheckConditions(TerritorySpawn territory, IEnumerable<SpawnConditionInfo> conditionInfos)
        {
            foreach (var condition in conditionInfos)
            {
                foreach (var group in condition.SpawnGroups)
                {
                    var variables = new Dictionary<string, int>();
                    foreach (var item in condition.ConditionParam.VariableNames)
                    {
                        if (territory.LevelInstance.ContainsSpawnConditionVariable(item))
                            variables.Add(item, territory.LevelInstance.GetSpawnConditionVariable(item));
                    }
                    if (!condition.ConditionParam.Validation(variables))
                    {
                        foreach (var info in group.SpawnGroupInfos)
                        {
                            foreach (var npcInfo in info.NpcInfos.Infos)
                            {
                                if (npcInfo.VisibleObjects != null)
                                {
                                    foreach (var visibleObject in npcInfo.VisibleObjects)
                                    {
                                        visibleObject.Controller.Delete();
                                    }
                                }
                            }
                            foreach (var npcInfos in info.NpcInfos.PartyInfos)
                            {
                                if (npcInfos.VisibleObjects != null)
                                {
                                    foreach (var visibleObject in npcInfos.VisibleObjects)
                                    {
                                        visibleObject.Controller.Delete();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        SpawnGroup(territory.LevelInstance, territory, group);
                    }
                }
            }
        }
    }
}
