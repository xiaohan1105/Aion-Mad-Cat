using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter.Models
{
    public class SimpleUseItem : IQuest
    {
        [XmlAttribute("id")]
        public int Id { get; set; }
        [XmlElement("use_item_name")]
        public string use_item_name;
        [XmlElement("give_item")]
        public string give_item;
        [XmlElement("remove_item1")]
        public string remove_item1;
        [XmlElement("give_item1")]
        public string give_item1;
        [XmlElement("remove_item2")]
        public string remove_item2;
        [XmlElement("give_item2")]
        public string give_item2;
        [XmlElement("remove_item3")]
        public string remove_item3;
        [XmlElement("give_item3")]
        public string give_item3;
        [XmlElement("talk_npc1")]
        public string talk_npc1;
        [XmlElement("talk_npc2")]
        public string talk_npc2;
        [XmlElement("talk_npc3")]
        public string talk_npc3;
        [XmlElement("reward_npc_name")]
        public string reward_npc_name;
        [XmlElement("item_check")]
        public bool item_check;
    }
}
