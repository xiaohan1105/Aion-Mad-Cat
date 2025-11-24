using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Handlers
{
    public abstract class EventHandlers
    {
        [XmlIgnore]
        public abstract AOnEvent OnHyperlinkClickedEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnLevelUpEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnKilledNpcEvent { get; set; }
        [XmlIgnore]
        public abstract AOnEvent OnUseItemEvent { get; set; }

        public virtual void PostDeserialize(IQuestAiPattern questAiPattern)
        {
            OnHyperlinkClickedEvent?.PostDeserialize(questAiPattern);
            OnLevelUpEvent?.PostDeserialize(questAiPattern);
            OnKilledNpcEvent?.PostDeserialize(questAiPattern);
            OnUseItemEvent?.PostDeserialize(questAiPattern);
        }
    }
}
