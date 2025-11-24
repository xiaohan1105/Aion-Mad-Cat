using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("gather_srcs")]
    public class GatherSrcs : ITemplateFile<GatherSrcTemplate>
    {
        [XmlElement("gather_src")]
        public List<GatherSrcTemplate> Templates { get; set; }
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
