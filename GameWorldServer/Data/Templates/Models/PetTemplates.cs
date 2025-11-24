using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_toypets")]
    public class PetTemplates : ITemplateFile<PetTemplate>
    {
        [XmlElement("client_toypet")]
        public List<PetTemplate> Templates { get; set; }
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
