using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.Hunt.Events;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Handlers
{
    public class HuntEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_h", typeof(OnHyperlinkClickedH))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        [XmlElement("on_killed_npc_h", typeof(OnKilledNpcH))]
        public override AOnEvent OnKilledNpcEvent { get; set; }
        public override AOnEvent OnLevelUpEvent { get; set; }
        public override AOnEvent OnUseItemEvent { get; set; }

        public override void PostDeserialize(IQuestAiPattern questAiPattern)
        {
            //OnHyperlinkClickedEvent = OnHyperlinkClickedHEvent;
            //OnKilledNpcEvent = OnKilledNpcHEvent;
            //base.PostDeserialize(questAiPattern);
        }
    }
}
