using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates.Enchantment
{
    public class EnchantCpstoneTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("base_cpstone")]
        public short BaseCpstone;
        [XmlArray("enchant_cpstone_list")]
        [XmlArrayItem("data")]
        public EnchantCpstonePoint[] EnchantCpstonePoints;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
        }
        public int GetLevel(byte enchantLevel)
        {
            if (EnchantCpstonePoints.Length < enchantLevel) return 0;
            return EnchantCpstonePoints[enchantLevel - 1].Point + BaseCpstone;
        }
    }
    public class EnchantCpstonePoint
    {
        [XmlElement("enchant_cpstone")]
        public short Point;
    }
}
