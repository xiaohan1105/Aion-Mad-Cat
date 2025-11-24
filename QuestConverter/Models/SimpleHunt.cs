using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter.Models
{
    public class SimpleHunt : IQuest
    {
        [XmlAttribute("id")]
        public int Id { get; set; }
        [XmlElement("acquired_npc_name")]
        public string acquired_npc_name;
        [XmlElement("give_item")]
        public string give_item;
        [XmlElement("count1")]
        public short count1;
        [XmlElement("monster1")]
        public string monster1;
        [XmlElement("count2")]
        public short count2;
        [XmlElement("monster2")]
        public string monster2;
        [XmlElement("count3")]
        public short count3;
        [XmlElement("monster3")]
        public string monster3;
        [XmlElement("count4")]
        public short count4;
        [XmlElement("monster4")]
        public string monster4;
        [XmlElement("count5")]
        public short count5;
        [XmlElement("monster5")]
        public string monster5;
        [XmlElement("reward_npc_name")]
        public string reward_npc_name;
    }
}
