using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates.Enchantment
{
    public class ItemAuthorizeTemplate : IEnchantmentTable, ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("stat_type")]
        public string stat_type;
        [XmlArray("enchant_attr_list")]
        [XmlArrayItem("data")]
        public EnchantAttr[] EnchantAttrs { get; set; }
        [XmlElement("start_limitless")]
        public byte StartLimitless { get; set; }
        [XmlArray("limitless_attr_list")]
        [XmlArrayItem("data")]
        public LimitlessAttr[] LimitlessAttrs { get; set; }
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (EnchantAttrs != null)
            {
                foreach (var attr in EnchantAttrs)
                {
                    attr.PostDeserialize();
                }
            }
            if (LimitlessAttrs != null)
            {
                foreach (var attr in LimitlessAttrs)
                {
                    attr.PostDeserialize();
                }
            }
        }
    }
}
