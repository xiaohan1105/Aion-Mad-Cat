using QuestConverter.Patterns.UseItem.Events;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Handlers
{
    public class UseItemEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_ui")]
        public OnHyperlinkClickedUI OnHyperlinkClickedUIEvent;
        [XmlElement("on_use_item_ui")]
        public OnUseItemUI OnUseItemUIEvent;
    }
}
