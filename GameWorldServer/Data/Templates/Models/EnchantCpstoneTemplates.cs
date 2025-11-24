using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates.Enchantment;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_enchant_cpstones")]
    public class EnchantCpstoneTemplates : ITemplateFile<EnchantCpstoneTemplate>
    {
        [XmlElement("client_enchant_cpstone")]
        public List<EnchantCpstoneTemplate> Templates { get; set; }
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
