using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Handlers
{
    public class BaseEventHandlers : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked", typeof(OnHyperlinkClicked))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        [XmlElement("on_level_up", typeof(OnLevelUp))]
        public override AOnEvent OnLevelUpEvent { get; set; }
        [XmlElement("on_killed_npc", typeof(OnKilledNpc))]
        public override AOnEvent OnKilledNpcEvent { get; set; }
        [XmlElement("on_use_item", typeof(OnUseItem))]
        public override AOnEvent OnUseItemEvent { get; set; }

        public override void PostDeserialize(IQuestAiPattern questAiPattern)
        {
            OnHyperlinkClickedEvent?.PostDeserialize(questAiPattern);
            OnLevelUpEvent?.PostDeserialize(questAiPattern);
            OnKilledNpcEvent?.PostDeserialize(questAiPattern);
            OnUseItemEvent?.PostDeserialize(questAiPattern);
        }
    }
}
