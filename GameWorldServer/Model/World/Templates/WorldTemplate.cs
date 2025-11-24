using Common.Models;
using GameWorldServer.Data;
using GameWorldServer.Model.World.Templates.Locations;
using GameWorldServer.Model.World.Templates.Spawns;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    [XmlRoot("world")]
    public class WorldTemplate : ITemplateFile<WorldTemplate>, ITemplate
    {
        [XmlIgnore]
        public List<WorldTemplate> Templates => new List<WorldTemplate>(new WorldTemplate[] { this });
        [XmlIgnore]
        public int Size => NpcSpawns.Territories.Count;
        [XmlIgnore]
        public WorldIdTemplate WorldIdTemplate;
        public int Id => WorldIdTemplate?.Id ?? 0;
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("dead_start_at_default")]
        [XmlArrayItem("data")]
        public Point3Dir[] DeadStartAtDefault;
        [XmlArray("seedpoints")]
        [XmlArrayItem("seedpoint")]
        public Point3[] SeedPoints;
        [XmlArray("location_alias_list")]
        [XmlArrayItem("location_alias")]
        public LocationAlias[] LocationAliases;
        [XmlElement("way_point_list")]
        public WayPointList WayPointList;
        [XmlElement("npc_spawn")]
        public TerritorySpawns NpcSpawns;
        [XmlElement("harvest_spawn")]
        public TerritorySpawns HarvestSpawns;
        [XmlArray("object_spawn_info")]
        [XmlArrayItem("data")]
        public ObjectSpawnInfo[] ObjectSpawns;

        [XmlIgnore]
        public Dictionary<string, LocationAlias> LocationAliasList;

        public void PostDeserialize(string fileName)
        {
            if (DataManager.Instance.WorldIdTemplates.Contains(Name))
            {
                WayPointList?.PostDeserialize();
                LocationAliasList = new Dictionary<string, LocationAlias>();
                if (LocationAliases != null)
                {
                    foreach (var alias in LocationAliases)
                    {
                        alias.PostDeserialize();
                        LocationAliasList.Add(alias.Name, alias);
                    }
                }
                NpcSpawns?.PostDeserialize();
                HarvestSpawns?.PostDeserialize();
                foreach (var objectSpawn in ObjectSpawns)
                {
                    objectSpawn?.PostDeserialize();
                }
                WorldIdTemplate = DataManager.Instance.WorldIdTemplates[Name];
            }
        }
    }
}
