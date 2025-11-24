using QuestPatternEditor.Aion.Events;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion
{
    public class EventHandlers
    {
        [XmlElement("on_hyperlink_clicked")]
        public OnHyperlinkClicked OnHyperlinkClickedEvent;
        [XmlElement("on_level_up")]
        public OnLevelUp OnLevelUpEvent;
        [XmlElement("on_killed_npc")]
        public OnKilledNpc OnKilledNpcEvent;
        [XmlElement("on_use_item")]
        public OnUseItem OnUseItemEvent;
    }
}
