using System.Xml.Serialization;

namespace QuestConverter.Models
{
    public class SimpleCollectItem : IQuest
    {
        [XmlAttribute("id")]
        public int Id { get; set; }
        [XmlElement("acquired_npc_name")]
        public string acquired_npc_name;
        [XmlElement("give_item")]
        public string give_item;
        [XmlElement("reward_npc_name")]
        public string reward_npc_name;
    }
}
