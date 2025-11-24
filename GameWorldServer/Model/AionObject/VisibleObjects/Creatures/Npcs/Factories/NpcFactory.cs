using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Factories;
using GameWorldServer.Model.Abyss;
using GameWorldServer.Model.Abyss.Enums;
using GameWorldServer.Model.Ai.Attributes;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.Ai.Npc.Abyss;
using GameWorldServer.Model.Ai.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Templates.Spawns;
using MathCore;
using System;
using System.Linq;
using System.Reflection;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Factories
{
    public class NpcFactory
    {
        public static NpcObject CreateNpc(int templateId, Vector3F spawnPoint = default, string wayPathName = null, ushort editorId = 0, PlayerObject master = null, AbyssInfo abyssInfo = null)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(templateId)) return null;
            var template = DataManager.Instance.NpcTemplates[templateId];
            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = spawnPoint.X,
                    Y = spawnPoint.Y,
                    Z = spawnPoint.Z
                },
                EditorId = editorId,
                WayPointNames = new string[] { wayPathName }
            };
            point.PostDeserialize();
            return CreateNpc(template, point, master, abyssInfo);
        }
        public static NpcObject CreateNpc(string templateName, Vector3F spawnPoint = default, string wayPathName = null, ushort editorId = 0, PlayerObject master = null, AbyssInfo abyssInfo = null)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];
            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = spawnPoint.X,
                    Y = spawnPoint.Y,
                    Z = spawnPoint.Z
                },
                EditorId = editorId,
                WayPointNames = new string[] { wayPathName }
            };
            point.PostDeserialize();
            return CreateNpc(template, point, master, abyssInfo);
        }
        public static NpcObject CreatePartyNpc(string templateName, PartyNpcSpawnPoint partyNpcSpawnPoint, LocationTemplate spawnPoint, Vector3F spawnPosition, PlayerObject master = null, AbyssInfo abyssInfo = null)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];
            PartyMemberLocation point = (PartyMemberLocation)spawnPoint.Clone();
            point.Position.X = spawnPosition.X;
            point.Position.Y = spawnPosition.Y;
            point.Position.Z = spawnPosition.Z;
            point.PostDeserialize();
            point.PostDeserialize(partyNpcSpawnPoint);
            return CreateNpc(template, point, master, abyssInfo);
        }
        public static HomingObject CreateHoming(string templateName, ACreatureObject creator, byte lvl, byte attackCount)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];

            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = creator.WorldPosition.X,
                    Y = creator.WorldPosition.Y,
                    Z = creator.WorldPosition.Z
                },
                Dir = creator.WorldPosition.Heading
            };
            point.PostDeserialize();

            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);
            ANpcAi npcAi = new BlankNpcAi();
            GameNpcAiPattern pattern = null;
            if (template.AiName != null)
            {
                if (DataManager.Instance.NpcAiPatterns.Contains(template.AiName))
                {
                    pattern = DataManager.Instance.NpcAiPatterns[template.AiName];
                    npcAi = new NpcAi(pattern);
                }
                else
                {
                    npcAi = GetNpcAi(template.AiName);
                }
            }

            HomingObject newHoming = new HomingObject(objectId, template, new SummonedController<ACreatureObject>(npcAi), point, creator, lvl, attackCount);
            newHoming.Controller.SetOwner(newHoming);

            if (attackCount > 0)
            {
                newHoming.ObserverController.AddObserver(ActionObserver.CreateAttackAction((c) =>
                {
                    if (--newHoming.AttackCount <= 0)
                    {
                        newHoming.Controller.Delete();
                    }
                }));
            }

            return newHoming;
        }
        public static TrapObject CreateTrap(string templateName, ACreatureObject creator, Vector3F position)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];

            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = position.X,
                    Y = position.Y,
                    Z = position.Z
                }
            };
            point.PostDeserialize();

            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);
            ANpcAi npcAi = new BlankNpcAi();
            GameNpcAiPattern pattern = null;
            if (template.AiName != null)
            {
                if (DataManager.Instance.NpcAiPatterns.Contains(template.AiName))
                {
                    pattern = DataManager.Instance.NpcAiPatterns[template.AiName];
                    npcAi = new NpcAi(pattern);
                }
                else
                {
                    npcAi = GetNpcAi(template.AiName);
                }
            }

            TrapObject newTrap = new TrapObject(objectId, template, new SummonedController<ACreatureObject>(npcAi), point, creator);
            newTrap.Controller.SetOwner(newTrap);

            return newTrap;
        }
        public static SkillAreaObject CreateSkillArea(string templateName, ACreatureObject creator, Vector3F position)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];

            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = position.X,
                    Y = position.Y,
                    Z = position.Z
                }
            };
            point.PostDeserialize();

            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);
            ANpcAi npcAi = new BlankNpcAi();
            GameNpcAiPattern pattern = null;
            if (template.AiName != null)
            {
                if (DataManager.Instance.NpcAiPatterns.Contains(template.AiName))
                {
                    pattern = DataManager.Instance.NpcAiPatterns[template.AiName];
                    npcAi = new NpcAi(pattern);
                }
                else
                {
                    npcAi = GetNpcAi(template.AiName);
                }
            }

            SkillAreaObject newSkillArea = new SkillAreaObject(objectId, template, new SummonedController<ACreatureObject>(npcAi), point, creator);
            newSkillArea.Controller.SetOwner(newSkillArea);

            return newSkillArea;
        }
        public static TotemObject CreateTotem(string templateName, ACreatureObject creator, Vector3F position)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];

            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = position.X,
                    Y = position.Y,
                    Z = position.Z
                }
            };
            point.PostDeserialize();

            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);
            ANpcAi npcAi = new BlankNpcAi();
            GameNpcAiPattern pattern = null;
            if (template.AiName != null)
            {
                if (DataManager.Instance.NpcAiPatterns.Contains(template.AiName))
                {
                    pattern = DataManager.Instance.NpcAiPatterns[template.AiName];
                    npcAi = new NpcAi(pattern);
                }
                else
                {
                    npcAi = GetNpcAi(template.AiName);
                }
            }

            TotemObject newTotem = new TotemObject(objectId, template, new SummonedController<ACreatureObject>(npcAi), point, creator);
            newTotem.Controller.SetOwner(newTotem);

            return newTotem;
        }
        public static ServantObject CreateServant(string templateName, ACreatureObject creator, Vector3F position)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];

            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = position.X,
                    Y = position.Y,
                    Z = position.Z
                }
            };
            point.PostDeserialize();

            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);
            ANpcAi npcAi = new BlankNpcAi();
            GameNpcAiPattern pattern = null;
            if (template.AiName != null)
            {
                if (DataManager.Instance.NpcAiPatterns.Contains(template.AiName))
                {
                    pattern = DataManager.Instance.NpcAiPatterns[template.AiName];
                    npcAi = new NpcAi(pattern);
                }
                else
                {
                    npcAi = GetNpcAi(template.AiName);
                }
            }

            ServantObject newServant = new ServantObject(objectId, template, new SummonedController<ACreatureObject>(npcAi), point, creator);
            newServant.Controller.SetOwner(newServant);

            return newServant;
        }

        public static GroupGateObject CreateGroupGate(string templateName, ACreatureObject creator, Vector3F position)
        {
            if (!DataManager.Instance.NpcTemplates.Contains(Utility.Normalize(templateName))) return null;
            var template = DataManager.Instance.NpcTemplates[Utility.Normalize(templateName)];

            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = position.X,
                    Y = position.Y,
                    Z = position.Z
                }
            };
            point.PostDeserialize();

            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);
            ANpcAi npcAi = new BlankNpcAi();
            GameNpcAiPattern pattern = null;
            if (template.AiName != null)
            {
                if (DataManager.Instance.NpcAiPatterns.Contains(template.AiName))
                {
                    pattern = DataManager.Instance.NpcAiPatterns[template.AiName];
                    npcAi = new NpcAi(pattern);
                }
                else
                {
                    npcAi = GetNpcAi(template.AiName);
                }
            }

            GroupGateObject newGroupGate = new GroupGateObject(objectId, template, new SummonedController<ACreatureObject>(npcAi), point, creator);
            newGroupGate.Controller.SetOwner(newGroupGate);

            return newGroupGate;
        }
        static NpcObject CreateNpc(NpcTemplate template, LocationTemplate spawnPoint, PlayerObject master, AbyssInfo abyssInfo)
        {
            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);
            ANpcAi npcAi = new BlankNpcAi();
            GameNpcAiPattern pattern = null;
            if (template.AiName != null)
            {
                if (DataManager.Instance.NpcAiPatterns.Contains(template.AiName))
                {
                    pattern = DataManager.Instance.NpcAiPatterns[template.AiName];
                    npcAi = new NpcAi(pattern);//TODO replace
                }
                else
                {
                    npcAi = GetNpcAi(template.AiName);
                }
            }
            if (spawnPoint is SpawnLocation && ((SpawnLocation)spawnPoint).AiName != null && DataManager.Instance.NpcAiPatterns.Contains(((SpawnLocation)spawnPoint).AiName))
            {
                pattern = DataManager.Instance.NpcAiPatterns[((SpawnLocation)spawnPoint).AiName];
                npcAi = new NpcAi(pattern);
            }
            NpcObject newNpc;
            if (abyssInfo != null)
            {
                switch (template.AbyssNpcType)
                {
                    case AbyssNpcType.Boss:
                        break;
                    case AbyssNpcType.Artifact:
                        break;
                    case AbyssNpcType.Guard:
                        break;
                    case AbyssNpcType.ShieldNpcOn:
                        npcAi = new ShieldNpcOnAi(npcAi);
                        break;
                    case AbyssNpcType.ShieldNpcOff:
                        npcAi = new ShieldNpcOffAi(npcAi);
                        break;
                    case AbyssNpcType.Door:
                        break;
                    case AbyssNpcType.Doorrepair:
                        break;
                    case AbyssNpcType.Etc:
                        break;
                    case AbyssNpcType.Defender:
                        break;
                    case AbyssNpcType.Raid:
                        break;
                    case AbyssNpcType.Teleporter:
                        break;
                    case AbyssNpcType.ArtifactEffectCore:
                        break;
                    default:
                        break;
                }
                newNpc = new AbyssNpcObject(objectId, template, new NpcController(npcAi), spawnPoint, abyssInfo, master);
            }
            else
            {
                newNpc = new NpcObject(objectId, template, new NpcController(npcAi), spawnPoint, master);
            }
            newNpc.Controller.SetOwner(newNpc);

            return newNpc;
        }
        static ANpcAi GetNpcAi(string npcAiName)
        {//TODO replace
            var targetType = (from type in Assembly.GetExecutingAssembly().GetTypes()
                              where !type.IsAbstract
                              where type.IsClass
                              where !type.IsGenericType
                              where typeof(ANpcAi).IsAssignableFrom(type)
                              where type.IsDefined(typeof(AiName), false)
                              where type.GetCustomAttribute<AiName>().Name.Equals(npcAiName, StringComparison.OrdinalIgnoreCase)
                              select type).FirstOrDefault();
            if (targetType != null && targetType != default)
            {
                return (ANpcAi)Activator.CreateInstance(targetType);
            }
            return new NpcGeneralAi();
        }
    }
}
