using QuestConverter.Patterns.Combine.Events;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Handlers
{
    public class CombineEventHandlers : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_co")]
        public OnHyperlinkClickedCo OnHyperlinkClickedCiEvent;
    }
}
