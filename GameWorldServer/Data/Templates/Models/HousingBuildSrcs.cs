using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("housing_buildings")]
    public class HousingBuildSrcs : ITemplateFile<HousingBuildSrcTemplate>
    {
        [XmlElement("housing_building")]
        public List<HousingBuildSrcTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
