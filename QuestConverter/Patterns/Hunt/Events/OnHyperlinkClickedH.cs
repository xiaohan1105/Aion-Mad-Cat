using QuestConverter.Patterns;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Hunt.Events
{
    public class OnHyperlinkClickedH
    {
        [XmlElement("acquired_npc")]
        public string AcquiredNpc;
        [XmlElement("give_item")]
        public string give_item;
        [XmlElement("reward_npc")]
        public string RewardNpc;
        public bool RewardNpcSpecified { get => RewardNpc != AcquiredNpc; }
    }
}
