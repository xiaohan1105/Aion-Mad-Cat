using ClientLevelConverter.WorldTemplate;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace ClientLevelConverter
{
    [XmlRoot("spawns")]
    public class EncomSpawn
    {
        [XmlElement("spawn_map")]
        public SpawnMap SpawnMaps;
    }
    public class SpawnMap
    {
        [XmlAttribute("map_id")]
        public int MapId;
        [XmlElement("spawn")]
        public List<Spawn> Spawns;
    }
    public class Spawn
    {
        [XmlAttribute("npc_id")]
        public int npc_id;
        [XmlAttribute("respawn_time")]
        public int respawn_time;
        [XmlElement("spot")]
        public List<SpawnSpot> Spots;
    }
    public class SpawnSpot
    {
        [XmlAttribute("x")]
        public float x;
        [XmlAttribute("y")]
        public float y;
        [XmlAttribute("z")]
        public float z;
        [XmlAttribute("h")]
        public byte h;
        [XmlAttribute("walker_id")]
        public string walker_id;
        [XmlAttribute("entity_id")]
        public int entity_id;
    }
}
