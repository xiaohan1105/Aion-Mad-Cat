using GameWorldServer.Model.Stats.Enums;
using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates.Enchantment
{
    public class LimitlessAttr
    {
        [XmlElement("index")]
        public byte Index;
        [XmlElement("attr_name")]
        public string AttrName;
        [XmlElement("attr_value")]
        public string AttrValue;
        [XmlElement("random_enchant")]
        public short? RandomEnchant;
        [XmlElement("random_range")]
        public short? RandomRange;
        [XmlElement("random_prob")]
        public short? RandomProb;
        [XmlIgnore]
        public EnchantmentStatType StatName;
        [XmlIgnore]
        public int Value;
        [XmlIgnore]
        public bool Bonus;
        [XmlIgnore]
        public bool Percent;
        public void PostDeserialize()
        {
            StatName = Enum.Parse<EnchantmentStatType>(AttrName.Replace("_", ""), true);
            Value = int.Parse(AttrValue.Replace("%", ""));
            Bonus = AttrName.Contains("_O");
            Percent = AttrValue.Contains("%");
        }
    }
}
