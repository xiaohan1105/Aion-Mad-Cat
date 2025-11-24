using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using static QuestConverter.Patterns.Talk.Events.OnHyperlinkClickedT;

namespace QuestConverter.Patterns.UseItem.Events
{
    public class OnHyperlinkClickedUI
    {
        [XmlElement("reward_npc")]
        public string RewardNpc;
        [XmlElement("give_item")]
        public List<ItemTag> GiveItems;
        [XmlElement("remove_item")]
        public List<ItemTag> RemoveItems;
        [XmlElement("talk_npc")]
        public List<TalkNpcTag> TalkNpcs;
        [XmlElement("item_check")]
        public bool ItemCheck = false;
        public bool ItemCheckSpecified { get => ItemCheck; }
    }
}
