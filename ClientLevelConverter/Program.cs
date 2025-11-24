using ClientLevelConverter.WorldTemplate;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace ClientLevelConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            //var npcById = new Dictionary<int, NpcTemplate>();
            //var ser = new XmlSerializer(typeof(ClientNpcs));
            //ClientNpcs clientNpcs = (ClientNpcs)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_abyss_monster.xml"));
            //foreach (var npc in clientNpcs.Templates)
            //{
            //    if (!npcById.ContainsKey(npc.ID))
            //        npcById.Add(npc.ID, npc);
            //}
            //clientNpcs = (ClientNpcs)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_monster.xml"));
            //foreach (var npc in clientNpcs.Templates)
            //{
            //    if (!npcById.ContainsKey(npc.ID))
            //        npcById.Add(npc.ID, npc);
            //}
            //clientNpcs = (ClientNpcs)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_npc.xml"));
            //foreach (var npc in clientNpcs.Templates)
            //{
            //    if (!npcById.ContainsKey(npc.ID))
            //        npcById.Add(npc.ID, npc);
            //}
            //clientNpcs = (ClientNpcs)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_std_abyss_monster.xml"));
            //foreach (var npc in clientNpcs.Templates)
            //{
            //    if (!npcById.ContainsKey(npc.ID))
            //        npcById.Add(npc.ID, npc);
            //}
            //clientNpcs = (ClientNpcs)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_std_monster.xml"));
            //foreach (var npc in clientNpcs.Templates)
            //{
            //    if (!npcById.ContainsKey(npc.ID))
            //        npcById.Add(npc.ID, npc);
            //}
            //ser = new XmlSerializer(typeof(Mission));
            //var file = (Mission)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\ClientWork\Levels\Ab1 58\mission_mission0.xml"));
            //ser = new XmlSerializer(typeof(EncomSpawn));
            //var encomSpawn = (EncomSpawn)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\ClientWork\spawns\Npcs\400010000_Reshanta.xml"));
            //var list = new Dictionary<Enums.Type, List<Mission.Object>>();
            //foreach (var item in file.ObjectsElements.ObjectsEntities)
            //{
            //    if (!list.ContainsKey(item.Type))
            //        list.Add(item.Type, new List<Mission.Object>());

            //    list[item.Type].Add(item);
            //}
            //foreach (var item in file.ObjectsElements.EntityEntities)
            //{
            //    if (!list.ContainsKey(item.Type))
            //        list.Add(item.Type, new List<Mission.Object>());

            //    list[item.Type].Add(item);
            //}
            //ser = new XmlSerializer(typeof(Mission));
            //World world = new World();
            //world.Name = "ab1";
            //var dead_start_at_default = list[Enums.Type.StartPoint];
            //world.StartPositions = new PositionWithDir[dead_start_at_default.Count];
            //for (int i = 0; i < dead_start_at_default.Count; i++)
            //{
            //    world.StartPositions[i] = new PositionWithDir
            //    {
            //        x = float.Parse(dead_start_at_default[i].Pos.Split(',')[0].Replace(".", ",")),
            //        y = float.Parse(dead_start_at_default[i].Pos.Split(',')[1].Replace(".", ",")),
            //        z = float.Parse(dead_start_at_default[i].Pos.Split(',')[2].Replace(".", ",")),
            //        dir = dead_start_at_default[i].dir
            //    };
            //}
            //var seedPoints = list[Enums.Type.SeedPoint];
            //world.Seedpoints = new Position[seedPoints.Count];
            //for (int i = 0; i < seedPoints.Count; i++)
            //{
            //    world.Seedpoints[i] = new Position
            //    {
            //        x = float.Parse(seedPoints[i].Pos.Split(',')[0].Replace(".", ",")),
            //        y = float.Parse(seedPoints[i].Pos.Split(',')[1].Replace(".", ",")),
            //        z = float.Parse(seedPoints[i].Pos.Split(',')[2].Replace(".", ","))
            //    };
            //}
            //var alias = list[Enums.Type.Location];
            //world.LocationAlias = new LocationAlias[alias.Count];
            //for (int i = 0; i < alias.Count; i++)
            //{
            //    world.LocationAlias[i] = new LocationAlias
            //    {
            //       Name = alias[i].Name,
            //       Locations = new PositionWithDir[]
            //       {
            //           new PositionWithDir()
            //           {
            //                x = float.Parse(alias[i].Pos.Split(',')[0].Replace(".", ",")),
            //                y = float.Parse(alias[i].Pos.Split(',')[1].Replace(".", ",")),
            //                z = float.Parse(alias[i].Pos.Split(',')[2].Replace(".", ","))
            //           }
            //       }
            //    };
            //}
            //world.NpcSpawnTerritories = new NpcSpawnList();
            //world.NpcSpawnTerritories.Territories = new List<Territory>();

            //foreach (var spawn in encomSpawn.SpawnMaps.Spawns)
            //{
            //    foreach (var spot in spawn.Spots)
            //    {
            //        world.NpcSpawnTerritories.Territories.Add(new Territory()
            //        {
            //            Name = $"{npcById[spawn.npc_id].Name}_territory",
            //            Npcs = new NpcSpawnLocation[]
            //            {
            //                new NpcSpawnLocation()
            //                {
            //                    Position = new SpawnPosition
            //                    {
            //                        X = spot.x,
            //                        Y = spot.y,
            //                        Z = spot.z
            //                    },
            //                    EditorId = (ushort)spot.entity_id,
            //                    Count = 1,
            //                    Dir = spot.h,
            //                    Name = npcById[spawn.npc_id].Name,
            //                    SpawnTime = spawn.respawn_time
            //                }
            //            }
            //        });
            //    }
            //}

            //ser = new XmlSerializer(typeof(World));
            //ser.Serialize(File.OpenWrite(@".\ab1.xml"), world);



            var ser = new XmlSerializer(typeof(World));

            World world = (World)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Downloads\_AION_LIVE_MAP\map.450319\Worlds\ab1\world.xml"));

            const float m_div = 0.75f;

            foreach (var death in world.DeadStartAtDefault)
            {
                death.X *= m_div;
                death.Y *= m_div;
                death.Z *= m_div;
            }
            foreach (var seed in world.SeedPoints)
            {
                seed.X *= m_div;
                seed.Y *= m_div;
                seed.Z *= m_div;
            }
            foreach (var alias in world.LocationAliases)
            {
                foreach (var point in alias.Points)
                {
                    point.X *= m_div;
                    point.Y *= m_div;
                    point.Z *= m_div;
                }
            }
            foreach (var way in world.WayPointList.WayPoints)
            {
                if (way.Points != null)
                foreach (var point in way.Points)
                {
                    point.X *= m_div;
                    point.Y *= m_div;
                    point.Z *= m_div;
                }
            }
            foreach (var territory in world.NpcSpawns.Territories)
            {
                foreach (var point in territory.PointsInfos.Points)
                {
                    point.X *= m_div;
                    point.Y *= m_div;
                    point.Z *= m_div;
                }
                foreach (var group in territory.SpawnGroups)
                {
                    foreach (var spawn in group.SpawnGroupInfos)
                    {
                        foreach (var npc in spawn.NpcInfos.Infos)
                        {
                            npc.Position.X *= m_div;
                            npc.Position.Y *= m_div;
                            npc.Position.Z *= m_div;
                        }
                        foreach (var npc in spawn.NpcInfos.PartyInfos)
                        {
                            npc.Position.X *= m_div;
                            npc.Position.Y *= m_div;
                            npc.Position.Z *= m_div;
                        }
                    }
                }
                foreach (var source in territory.SourceInfos)
                {
                    foreach (var npc in source.Infos)
                    {
                        npc.Position.X *= m_div;
                        npc.Position.Y *= m_div;
                        npc.Position.Z *= m_div;
                    }
                }
                foreach (var npcs in territory.NpcInfos)
                {
                    foreach (var npc in npcs.Infos)
                    {
                        npc.Position.X *= m_div;
                        npc.Position.Y *= m_div;
                        npc.Position.Z *= m_div;
                    }
                    foreach (var npc in npcs.PartyInfos)
                    {
                        npc.Position.X *= m_div;
                        npc.Position.Y *= m_div;
                        npc.Position.Z *= m_div;
                    }
                }
                if (territory.ConditionInfos != null)
                foreach (var condi in territory.ConditionInfos.Infos)
                {
                    foreach (var group in condi.SpawnGroups)
                    {
                        foreach (var spawn in group.SpawnGroupInfos)
                        {
                            foreach (var npc in spawn.NpcInfos.Infos)
                            {
                                npc.Position.X *= m_div;
                                npc.Position.Y *= m_div;
                                npc.Position.Z *= m_div;
                            }
                            foreach (var npc in spawn.NpcInfos.PartyInfos)
                            {
                                npc.Position.X *= m_div;
                                npc.Position.Y *= m_div;
                                npc.Position.Z *= m_div;
                            }
                        }
                    }
                }
            }
            if (world.HarvestSpawns != null)
            foreach (var territory in world.HarvestSpawns.Territories)
            {
                foreach (var point in territory.PointsInfos.Points)
                {
                    point.X *= m_div;
                    point.Y *= m_div;
                    point.Z *= m_div;
                }
                foreach (var group in territory.SpawnGroups)
                {
                    foreach (var spawn in group.SpawnGroupInfos)
                    {
                        foreach (var npc in spawn.NpcInfos.Infos)
                        {
                            npc.Position.X *= m_div;
                            npc.Position.Y *= m_div;
                            npc.Position.Z *= m_div;
                        }
                        foreach (var npc in spawn.NpcInfos.PartyInfos)
                        {
                            npc.Position.X *= m_div;
                            npc.Position.Y *= m_div;
                            npc.Position.Z *= m_div;
                        }
                    }
                }
                foreach (var source in territory.SourceInfos)
                {
                    foreach (var npc in source.Infos)
                    {
                        npc.Position.X *= m_div;
                        npc.Position.Y *= m_div;
                        npc.Position.Z *= m_div;
                    }
                }
                foreach (var npcs in territory.NpcInfos)
                {
                    foreach (var npc in npcs.Infos)
                    {
                        npc.Position.X *= m_div;
                        npc.Position.Y *= m_div;
                        npc.Position.Z *= m_div;
                    }
                    foreach (var npc in npcs.PartyInfos)
                    {
                        npc.Position.X *= m_div;
                        npc.Position.Y *= m_div;
                        npc.Position.Z *= m_div;
                    }
                }
                if (territory.ConditionInfos != null)
                foreach (var condi in territory.ConditionInfos.Infos)
                {
                    foreach (var group in condi.SpawnGroups)
                    {
                        foreach (var spawn in group.SpawnGroupInfos)
                        {
                            foreach (var npc in spawn.NpcInfos.Infos)
                            {
                                npc.Position.X *= m_div;
                                npc.Position.Y *= m_div;
                                npc.Position.Z *= m_div;
                            }
                            foreach (var npc in spawn.NpcInfos.PartyInfos)
                            {
                                npc.Position.X *= m_div;
                                npc.Position.Y *= m_div;
                                npc.Position.Z *= m_div;
                            }
                        }
                    }
                }
            }
            ser.Serialize(File.OpenWrite(@".\ab1.xml"), world);
        }
    }
    [XmlRoot("npc_clients")]
    public class ClientNpcs
    {
        [XmlElement("npc_client")]
        public List<NpcTemplate> Templates;
    }
    public class NpcTemplate
    {
        [XmlElement("id")]
        public int ID;
        [XmlElement("name")]
        public string Name;
        [XmlElement("desc")]
        public string Description;
    }
    [XmlRoot("Mission")]
    public class Mission
    {
        [XmlAnyElement]
        public List<XmlElement> Elements;
        [XmlElement("Objects")]
        public Objects ObjectsElements;
        public class Objects
        {
            [XmlElement("Object")]
            public List<Object> ObjectsEntities;
            [XmlElement("Entity")]
            public List<Entity> EntityEntities;
        }
        public interface IObject
        {
            public Enums.Type Type { get; }
        }
        public class Object : IObject
        {
            [XmlAttribute("Type")]
            public Enums.Type Type { get; set; }
            [XmlAttribute("Name")]
            public string Name;
            [XmlAttribute("Pos")]
            public string Pos;
            [XmlAttribute("npc")]
            public string Npc;
            [XmlAttribute("dir")]
            public short dir;

            public override string ToString()
            {
                return $"{Type} {Name} {Pos}";
            }
        }

        public class Entity : Object
        {
            [XmlAttribute("EntityId")]
            public int EntityId;
            public override string ToString()
            {
                return $"{Type} {Name} {Pos} {EntityId}";
            }
        }
    }
}
