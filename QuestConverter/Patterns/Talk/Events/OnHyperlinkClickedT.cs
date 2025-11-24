using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Talk.Events
{
    public class OnHyperlinkClickedT
    {
        [XmlElement("acquired_npc")]
        public string AcquiredNpc;
        [XmlElement("reward_npc")]
        public string RewardNpc;
        public bool RewardNpcSpecified { get => RewardNpc != AcquiredNpc; }
        [XmlElement("give_item")]
        public List<ItemTag> GiveItems;
        [XmlElement("remove_item")]
        public List<ItemTag> RemoveItems;
        [XmlElement("talk_npc")]
        public List<TalkNpcTag> TalkNpcs;
        [XmlElement("item_check")]
        public bool ItemCheck = false;
        public bool ItemCheckSpecified { get => ItemCheck; }

        public class TalkNpcTag
        {
            [XmlAttribute("section_val")]
            public short SectionVal = 1;
            public bool SectionValSpecified { get => SectionVal != 0; }
            [XmlText]
            public string Name;
        }
        public class ItemTag
        {
            [XmlAttribute("section_val")]
            public short SectionVal = 1;
            public bool SectionValSpecified { get => SectionVal != 0; }
            [XmlText]
            public string m_item;
        }
    }
}
