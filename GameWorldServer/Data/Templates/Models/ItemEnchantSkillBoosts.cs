using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates.Enchantment;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("item_skill_enhances")]
    public class ItemEnchantSkillBoosts : ITemplateFile<EnchantSkillBoost>
    {
        [XmlElement("item_skill_enhance")]
        public List<EnchantSkillBoost> Templates { get; set; }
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
