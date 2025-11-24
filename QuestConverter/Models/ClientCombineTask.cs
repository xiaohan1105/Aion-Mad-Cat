using QuestConverter.Models;
using System.Xml.Serialization;

namespace QuestConverter
{
    public class ClientCombineTask : IQuest
    {
        [XmlAttribute("id")]
        public int Id { get; set; }
        [XmlElement("task_npc")]
        public string task_npc;
        [XmlElement("combineskill")]
        public string combineskill;
        [XmlElement("combine_skillpoint")]
        public string combine_skillpoint;
        [XmlElement("recipe_name")]
        public string recipe_name;
        [XmlElement("product")]
        public string product;
        [XmlElement("give_component1")]
        public string give_component1 = "";
        [XmlElement("give_component2")]
        public string give_component2 = "";
        public string StartNpc => task_npc.Split(",")[0];
        public string EndNpc => task_npc.Split(",")[1];
    }
}
