using System.Xml.Serialization;

namespace QuestConverter.Patterns.CollectItems.Events
{
    public class OnHyperlinkClickedCi
    {
        [XmlElement("acquired_npc")]
        public string AcquiredNpc;
        [XmlElement("give_item")]
        public string m_giveItem;
        [XmlElement("reward_npc")]
        public string RewardNpc;
        public bool RewardNpcSpecified { get => RewardNpc != AcquiredNpc; }
    }
}
