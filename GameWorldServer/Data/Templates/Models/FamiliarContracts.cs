using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("familiar_contracts")]
    public class FamiliarContracts : ITemplateFile<FamiliarContract>
    {
        [XmlElement("familiar_contract")]
        public List<FamiliarContract> Templates { get; set; }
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
