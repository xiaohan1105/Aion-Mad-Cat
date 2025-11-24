using QuestConverter.Patterns;
using QuestConverter.Patterns.Hunt.Events;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Handlers
{
    public class HuntEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_h")]
        public OnHyperlinkClickedH OnHyperlinkClickedHEvent;
        [XmlElement("on_killed_npc_h")]
        public OnKilledNpcH OnKilledNpcHEvent;
    }
}
