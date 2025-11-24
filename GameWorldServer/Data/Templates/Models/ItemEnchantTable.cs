using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates.Enchantment;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("item_enchanttables")]
    public class ItemEnchantTable : ITemplateFile<ItemEnchantTemplate>
    {
        [XmlElement("item_enchanttable")]
        public List<ItemEnchantTemplate> Templates { get; set; }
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
