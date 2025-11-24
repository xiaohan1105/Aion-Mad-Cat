using Common.Models.Primitives;
using GameWorldServer.World.Level;
using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class TerritorySpawn
    {
        [XmlAnyAttribute]
        public List<XmlAttribute> OtherAttributes;
        [XmlAnyElement]
        public List<XmlElement> OtherElements;
        [XmlElement("name")]
        public string Name;
        [XmlAttribute("no_respawn")]
        public bool NoRespawn = false;
        [XmlAttribute("aerial_spawn")]
        public bool AerialSpawn = false;
        [XmlElement("weather_zone_name")]
        public string WeatherZoneName;
        [XmlElement("points_info")]
        public TerritoryPoints PointsInfos;
        [XmlElement("abyss_info")]
        public TerritoryAbyssInfo AbyssInfos;
        [XmlElement("spawn_group_list")]
        public List<SpawnGroupList> SpawnGroups;
        [XmlElement("npcs")]
        public List<NpcSpawns> NpcInfos;
        [XmlElement("sources")]
        public List<SourceSpawns> SourceInfos;
        [XmlElement("condition_info_list")]
        public SpawnConditionInfoList ConditionInfos;
        [XmlIgnore]
        public LevelInstance LevelInstance;
        [XmlIgnore]
        public BitSet LockedPosition;
        public void PostDeserialize()
        {
            PointsInfos?.PostDeserialize();
            LockedPosition = new BitSet(PointsInfos?.Points.Length ?? 1);
            ConditionInfos?.PostDeserialize(this);
            if (NpcInfos != null)
            {
                foreach (var item in NpcInfos)
                {
                    foreach (var npc in item.Infos)
                    {
                        npc.PostDeserialize(this);
                    }
                    foreach (var npc in item.PartyInfos)
                    {
                        npc.PostDeserialize(this);
                    }
                }
            }
            foreach (var group in SpawnGroups)
            {
                group.PostDeserialize(this);
            }
            foreach (var source in SourceInfos)
            {
                source.PostDeserialize(this);
            }
        }

        public override bool Equals(object obj)
        {
            return obj is TerritorySpawn spawn &&
                   Name == spawn.Name;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name);
        }
    }
}
