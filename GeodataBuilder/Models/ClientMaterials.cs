using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GeodataBuilder.Models
{
    [XmlRoot("materials")]
    public class ClientMaterials
    {
        [XmlElement("material")]
        public List<Material> Materials;
    }
    public class Material
    {
        [XmlElement("id")]
        public int id { get; set; }
        [XmlElement("material_name")]
        public string material_name { get; set; }
        public float change_speed { get; set; }
        public float pathfind_penalty { get; set; }
        [XmlElement("skill_name")]
        public string skill_name { get; set; }
        public byte skill_level { get; set; }
        public float skill_timer { get; set; }
        public string skill_target { get; set; }
    }
}
