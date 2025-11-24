using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace WorldInfoGenerator.Models
{
    [XmlRoot("world_spawn_infos")]
    public class ServerWorldFixNpcInfos
    {
        [XmlElement("world_spawn_info")]
        public List<ServerWorldFixNpcInfo> ServerWorldFixNpcInfo;

        public ServerWorldFixNpcInfos()
        {
            ServerWorldFixNpcInfo = new List<ServerWorldFixNpcInfo>();
        }
    }
    public class ServerWorldFixNpcInfo
    {
        [XmlAttribute("world_id")]
        public int WorldId;
        [XmlElement("npc_spawn_spots")]
        public List<FixNpcInfo> NpcInfos;

    }
    public class FixNpcInfo
    {
        int? _npcId = null;
        [XmlAttribute("npc_id")]
        public int NpcId { get => (int)_npcId; set => _npcId = (int)value; }
        public bool NpcIdSpecified { get => _npcId != null; }
        [XmlAttribute("item_use_area")]
        public string ItemUseArea = null;
        [XmlElement("spot")]
        public List<Spot> Spots;
        public FixNpcInfo()
        {
            Spots = new List<Spot>();
        }
    }
    [XmlRoot("spot")]
    public class Spot
    {
        [XmlIgnore]
        public int WorldId;
        [XmlIgnore]
        public int? NpcId;
        [XmlIgnore]
        public string ItemUseArea = null;
        int? _conditionSpawn = 0;
        [XmlAttribute("x")]
        public float X;
        [XmlAttribute("y")]
        public float Y;
        [XmlAttribute("z")]
        public float Z;
        [XmlAttribute("h")]
        public byte H;
        [XmlAttribute("way_point_name")]
        public string WayPointName = null;
        [XmlAttribute("condition")]
        public int ConditionSpawn { get => (int)_conditionSpawn; set => _conditionSpawn = (int)value; }
        public bool ConditionSpawnSpecified { get => _conditionSpawn > 0; }
    }
}
