using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_toypet_merchants")]
    public class PetMerchantTemplates : ITemplateFile<PetMerchantTemplate>
    {
        [XmlElement("client_toypet_merchant")]
        public List<PetMerchantTemplate> Templates { get; set; }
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
