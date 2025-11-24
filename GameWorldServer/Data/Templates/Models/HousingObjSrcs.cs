using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("housing_objects")]
    public class HousingObjSrcs : ITemplateFile<HousingObjSrcTemplate>
    {
        [XmlElement("housing_object")]
        public List<HousingObjSrcTemplate> Templates { get; set; }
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
