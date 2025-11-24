using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("items_src")]
    public class ItemSrcs : ITemplateFile<ItemSourceTemplate>
    {
        [XmlElement("item_src")]
        public List<ItemSourceTemplate> Templates { get; set; }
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
