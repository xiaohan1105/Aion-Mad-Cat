using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using static ClientLevelConverter.WorldTemplate.NpcSpawn.Location;

namespace ClientLevelConverter.WorldTemplate
{
    [XmlRoot("world")]
    public class World
    {
        [XmlArray("dead_start_at_default")]
        [XmlArrayItem("data")]
        public PointWithDir[] DeadStartAtDefault;
        [XmlArray("seedpoints")]
        [XmlArrayItem("seedpoint")]
        public Point[] SeedPoints;
        [XmlArray("location_alias_list")]
        [XmlArrayItem("location_alias")]
        public LocationAlias[] LocationAliases;
        [XmlElement("way_point_list")]
        public WayPointList WayPointList;
        [XmlElement("npc_spawn")]
        public NpcSpawn NpcSpawns;
        [XmlElement("harvest_spawn")]
        public NpcSpawn HarvestSpawns;
        [XmlAnyAttribute]
        public List<XmlAttribute> OtherAttributes;
        [XmlAnyElement]
        public List<XmlElement> OtherElements;
    }
    public class Point
    {
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
        [XmlElement("z")]
        public float Z;
    }
    public class PointWithDir : Point
    {
        [XmlElement("dir")]
        public short Dir;
    }
    public class LocationAlias
    {
        [XmlElement("name")]
        public string Name;
        [XmlArray("points")]
        [XmlArrayItem("data")]
        public PointWithDir[] Points;
    }
    [XmlRoot("way_point_list")]
    public class WayPointList
    {
        [XmlElement("way_point")]
        public List<WayPosition> WayPoints;
        [XmlIgnore]
        public Dictionary<string, WayPosition> WayPointByName;
        public class WayPosition
        {
            [XmlElement("name")]
            public string Name;
            [XmlElement("cutscene_id")]
            public short cutscene_id;
            [XmlElement("fly_path")]
            public string FlyPath;//Default false
            [XmlElement("target_abyss_id")]
            public int TargetAbyssId;
            [XmlElement("cutscene_playtime")]
            public int cutscene_playtime;
            [XmlElement("parent")]
            public string Parent;
            [XmlElement("relpos")]
            public Point Relpos;
            [XmlArray("points")]
            [XmlArrayItem("data")]
            public Point[] Points;
            [XmlAnyElement()]
            public List<XmlElement> XmlElements;
        }
    }
    [XmlRoot("npc_spawn")]
    public class NpcSpawn
    {
        [XmlElement("territory")]
        public List<TerritorySpawn> Territories;
        public class TerritorySpawn
        {
            [XmlAnyAttribute]
            public List<XmlAttribute> OtherAttributes;
            [XmlAnyElement]
            public List<XmlElement> OtherElements;
            [XmlElement("points_info")]
            public PointsInfo PointsInfos;
            [XmlElement("spawn_group_list")]
            public List<SpawnGroupList> SpawnGroups;
            [XmlElement("npcs")]
            public List<Npcs> NpcInfos;
            [XmlElement("sources")]
            public List<Sources> SourceInfos;
            [XmlElement("condition_info_list")]
            public ConditionInfoList ConditionInfos;

            public class PointsInfo
            {
                [XmlElement("move_area_points")]
                public MoveAreaPoints MoveAreaPointsData;
                [XmlArray("points")]
                [XmlArrayItem("data")]
                public PointWithMoveArea[] Points;
                [XmlElement("checksurfacez")]
                public float CheckSurfaceZ;
                [XmlAnyAttribute]
                public List<XmlAttribute> OtherAttributes;
                [XmlAnyElement]
                public List<XmlElement> OtherElements;

                public class MoveAreaPoints
                {
                    [XmlAttribute("moveAreaIndex")]
                    public byte MoveAreaIndex;
                    [XmlElement("data")]
                    public List<DataCor> Datas;
                    [XmlAnyAttribute]
                    public List<XmlAttribute> OtherAttributes;
                    [XmlAnyElement]
                    public List<XmlElement> OtherElements;
                    public class DataCor
                    {
                        [XmlElement("x")]
                        public float X;
                        [XmlElement("y")]
                        public float Y;
                    }
                }
                public class PointWithMoveArea : Point
                {
                    [XmlElement("moveareaindex")]
                    public byte MoveAreaIndex;
                    [XmlAnyAttribute]
                    public List<XmlAttribute> OtherAttributes;
                    [XmlAnyElement]
                    public List<XmlElement> OtherElements;
                }
            }
            public class SpawnGroupList
            {
                [XmlElement("spawn_group")]
                public List<SpawnGroup> SpawnGroupInfos;
                [XmlAnyAttribute]
                public List<XmlAttribute> OtherAttributes;
                [XmlAnyElement]
                public List<XmlElement> OtherElements;

                public class SpawnGroup
                {
                    [XmlElement("npcs")]
                    public Npcs NpcInfos;
                }
            }
            public class Npcs
            {
                [XmlElement("npc")]
                public List<Location> Infos;
                [XmlElement("party")]
                public List<PartyNpcSpawnPoint> PartyInfos;
                [XmlAnyAttribute]
                public List<XmlAttribute> OtherAttributes;
                [XmlAnyElement]
                public List<XmlElement> OtherElements;
            }
            public class ConditionInfoList
            {
                [XmlElement("condition_info")]
                public List<ConditionInfo> Infos;
                [XmlAnyAttribute]
                public List<XmlAttribute> OtherAttributes;
                [XmlAnyElement]
                public List<XmlElement> OtherElements;
                public class ConditionInfo
                {
                    [XmlElement("spawn_group_list")]
                    public List<SpawnGroupList> SpawnGroups;
                    [XmlAnyAttribute]
                    public List<XmlAttribute> OtherAttributes;
                    [XmlAnyElement]
                    public List<XmlElement> OtherElements;
                }
            }
            public class Sources
            {
                [XmlElement("source")]
                public List<Location> Infos;
                [XmlAnyAttribute]
                public List<XmlAttribute> OtherAttributes;
                [XmlAnyElement]
                public List<XmlElement> OtherElements;
            }
        }
        public class Location : ICloneable
        {
            [XmlElement("name")]
            public string Name;
            [XmlElement("pos")]
            public SpawnPosition Position;
            [XmlAnyAttribute]
            public List<XmlAttribute> OtherAttributes;
            [XmlAnyElement]
            public List<XmlElement> OtherElements;
            public object Clone()
            {
                return new Location
                {
                    Name = Name,
                    Position = Position,
                };
            }
            public struct SpawnPosition
            {
                [XmlElement("x")]
                public float X;
                [XmlElement("y")]
                public float Y;
                [XmlElement("z")]
                public float Z;
                [XmlElement("moveareaindex")]
                public byte MoveAreaIndex;
                [XmlAnyAttribute]
                public List<XmlAttribute> OtherAttributes;
                [XmlAnyElement]
                public List<XmlElement> OtherElements;
            }
            public class PartyNpcSpawnPoint : Location
            {
                [XmlElement("members")]
                public List<Location> MembersInfos;
                [XmlAnyAttribute]
                public List<XmlAttribute> OtherAttributes;
                [XmlAnyElement]
                public List<XmlElement> OtherElements;
            }
        }
        public class HarvestSpawn
        {
            [XmlElement("territory")]
            public List<TerritorySpawn> Territories;
            [XmlAnyAttribute]
            public List<XmlAttribute> OtherAttributes;
            [XmlAnyElement]
            public List<XmlElement> OtherElements;
        }
    }
}
