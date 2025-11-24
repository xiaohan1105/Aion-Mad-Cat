using QuestConverter.Patterns;
using QuestConverter.Patterns.CollectItems.Events;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Handlers
{
    public class CollectItemsEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_ci")]
        public OnHyperlinkClickedCi OnHyperlinkClickedCiEvent;
    }
}
