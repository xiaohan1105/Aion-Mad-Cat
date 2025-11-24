using System.Xml.Serialization;

namespace QuestConverter.Patterns.Combine.Events
{
    public class OnHyperlinkClickedCo
    {
        [XmlElement("acquired_npc")]
        public virtual string AcquiredNpc { get; set; }
        [XmlElement("reward_npc")]
        public virtual string RewardNpc { get; set; }
        [XmlElement("combineskill")]
        public virtual string Combineskill { get; set; }
        [XmlElement("combine_skillpoint")]
        public virtual string CombineSkillpoint { get; set; }
        [XmlElement("recipe_name")]
        public virtual string RecipeName { get; set; }
        [XmlElement("give_item")]
        public virtual string[] GiveItems { get; set; }
        [XmlElement("product_item")]
        public virtual string ProductItem { get; set; }
    }
}
