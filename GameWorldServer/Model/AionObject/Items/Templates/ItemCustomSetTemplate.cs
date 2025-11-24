using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class ItemCustomSetTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("custom_enchant_value")]
        public byte CustomEnchantValue;
        [XmlElement("custom_option_slot_1")]
        public string CustomOptionSlot_1;
        [XmlElement("custom_option_slot_2")]
        public string CustomOptionSlot_2;
        [XmlElement("custom_option_slot_3")]
        public string CustomOptionSlot_3;
        [XmlElement("custom_option_slot_4")]
        public string CustomOptionSlot_4;
        [XmlElement("custom_option_slot_5")]
        public string CustomOptionSlot_5;
        [XmlElement("custom_option_slot_6")]
        public string CustomOptionSlot_6;
        [XmlIgnore]
        public ItemTemplate CustomOptionSlot1Template;
        [XmlIgnore]
        public ItemTemplate CustomOptionSlot2Template;
        [XmlIgnore]
        public ItemTemplate CustomOptionSlot3Template;
        [XmlIgnore]
        public ItemTemplate CustomOptionSlot4Template;
        [XmlIgnore]
        public ItemTemplate CustomOptionSlot5Template;
        [XmlIgnore]
        public ItemTemplate CustomOptionSlot6Template;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            CustomOptionSlot_1 = Utility.Normalize(CustomOptionSlot_1);
            CustomOptionSlot_2 = Utility.Normalize(CustomOptionSlot_2);
            CustomOptionSlot_3 = Utility.Normalize(CustomOptionSlot_3);
            CustomOptionSlot_4 = Utility.Normalize(CustomOptionSlot_4);
            CustomOptionSlot_5 = Utility.Normalize(CustomOptionSlot_5);
            CustomOptionSlot_6 = Utility.Normalize(CustomOptionSlot_6);
        }
    }
}
