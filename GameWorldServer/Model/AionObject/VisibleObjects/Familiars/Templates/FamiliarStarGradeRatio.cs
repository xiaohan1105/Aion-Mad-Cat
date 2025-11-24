using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates
{
    public class FamiliarStarGradeRatio : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("sgrade_ratio_1")]
        public int StarGradeRatio_1;
        [XmlElement("sgrade_ratio_2")]
        public int StarGradeRatio_2;
        [XmlElement("sgrade_ratio_3")]
        public int StarGradeRatio_3;
        [XmlElement("sgrade_ratio_4")]
        public int StarGradeRatio_4;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
        }
    }
}
