using GameWorldServer.Model.Abyss.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class TerritoryAbyssInfo
    {
        [XmlElement("abyss_id")]
        public ushort AbyssId;
        [XmlElement("abyss_npcmaker_type")]
        public AbyssNpcmakerType AbyssNpcmakerType;

        [XmlElement("door")]
        public string Door;//default: true
        [XmlElement("shield")]
        public string shield;//default false
        [XmlElement("warp_spawn")]
        public int warp_spawn;

        [XmlElement("abyss_carrier_spawn_name")]
        public string AbyssCarrierSpawnName;

        [XmlElement("abyss_door_id")]
        public int abyss_door_id;
        [XmlElement("abyss_door_group_id")]
        public int abyss_door_group_id;

        [XmlElement("artifact_name")]
        public string artifact_name;
        [XmlElement("artifact_effect_no")]
        public short artifact_effect_no;
        [XmlElement("artifact_effect_core_loc")]
        public string artifact_effect_core_loc;
        [XmlElement("artifact_result_area1")]
        public string artifact_result_area1;
    }
}
