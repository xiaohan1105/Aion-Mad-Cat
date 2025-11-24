using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates
{
    public class HousingBuildSrcTemplate : ASourceTemplate
    {
        [XmlElement("category")]
        public SourceCategory Category;
        [XmlElement("type")]
        public string Type;
        [XmlElement("size")]
        public string Size;
        [XmlElement("flagscale1")]
        public string FlagScale1;
        [XmlElement("flagscale2")]
        public string FlagScale2;
    }
}
