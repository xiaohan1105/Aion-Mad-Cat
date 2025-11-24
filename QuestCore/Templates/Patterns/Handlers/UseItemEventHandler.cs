using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.UseItem.Events;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Handlers
{
    public class UseItemEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_ui", typeof(OnHyperlinkClickedUI))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        [XmlElement("on_use_item_ui", typeof(OnUseItemUI))]
        public override AOnEvent OnUseItemEvent { get; set; }
        public override AOnEvent OnLevelUpEvent { get; set; }
        public override AOnEvent OnKilledNpcEvent { get; set; }
    }
}
