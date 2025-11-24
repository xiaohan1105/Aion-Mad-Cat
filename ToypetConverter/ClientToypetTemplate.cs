using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace ToypetConverter
{
    [XmlRoot("client_toypets")]
    public class ClientToypetTemplates
    {
        [XmlElement("client_toypet")]
        public List<ClientToypetTemplate> Templates;
    }
    public class ClientToypetTemplate
    {
        [XmlElement("id")]
        public string Id;
        [XmlElement("name")]
        public string Name;
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("func_type1")]
        public string FuncType1;
        public bool FuncType1Specified { get => FuncType1 != null; }
        [XmlElement("func_type_name1")]
        public string FuncTypeName1;
        public bool FuncTypeName1Specified { get => FuncTypeName1 != null; }
        [XmlElement("func_type2")]
        public string FuncType2;
        public bool FuncType2Specified { get => FuncType2 != null; }
        [XmlElement("func_type_name2")]
        public string FuncTypeName2;
        public bool FuncTypeName2Specified { get => FuncTypeName2 != null; }
        [XmlElement("enemy_alarm")]
        public string EnemyAlarm; //default false
        public bool EnemyAlarmSpecified { get => EnemyAlarm != null; }
        [XmlElement("pet_condition_reward")]
        public string PetConditionReward;
        [XmlElement("customize_color")]
        public string CustomizeColor;
        [XmlElement("color")]
        public string Color;
        [XmlElement("bag")]
        public string Bag;
        public bool BagSpecified { get => Bag != null; }
        [XmlElement("customize_attach")]
        public string CustomizeAttach;
        [XmlElement("attach_mesh_size")]
        public string AttachMeshSize;
        [XmlElement("combat_reaction")]
        public string CombatReaction;
        [XmlElement("iserect")]
        public string Iserect;
        [XmlElement("bound_radius")]
        public XmlElement BoundRadius;
        [XmlElement("scale")]
        public string Scale;
        [XmlElement("altitude")]
        public string Altitude;
        [XmlElement("art_org_move_speed_normal_walk")]
        public string ArtOrgMoveSpeedNormalWalk;
        [XmlElement("art_org_speed_normal_run")]
        public string ArtOrgSpeedNormalRun;
    }
}
