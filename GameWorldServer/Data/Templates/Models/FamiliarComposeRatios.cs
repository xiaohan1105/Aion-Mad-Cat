using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("familiar_compose_ratios")]
    public class FamiliarComposeRatios : ITemplateFile<FamiliarComposeRatio>
    {
        [XmlElement("familiar_compose_ratio")]
        public List<FamiliarComposeRatio> Templates { get; set; }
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
