using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.Combines.Events;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Handlers
{
    internal class CombineEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_co", typeof(OnHyperlinkClickedCo))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        public override AOnEvent OnLevelUpEvent { get; set; }
        public override AOnEvent OnKilledNpcEvent { get; set; }
        public override AOnEvent OnUseItemEvent { get; set; }

        public override void PostDeserialize(IQuestAiPattern questAiPattern)
        {

        }
    }
}
