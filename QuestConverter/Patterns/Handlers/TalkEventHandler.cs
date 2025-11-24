using QuestConverter.Patterns;
using QuestConverter.Patterns.Talk.Events;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Handlers
{
    public class TalkEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_t")]
        public OnHyperlinkClickedT OnHyperlinkClickedTEvent;
    }
}
