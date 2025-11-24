using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestCore.Templates.Events
{
    public abstract class AOnEvent
    {
        #region Variables
        protected IQuestAiPattern m_questAiPattern;
        #endregion
        [XmlIgnore]
        public virtual List<EventPattern> EventPatterns { get; set; }
        public IQuestAiPattern QuestAiPattern => m_questAiPattern;
        public virtual void PostDeserialize(IQuestAiPattern questAiPattern) 
        {
            m_questAiPattern = questAiPattern;
        }
        public virtual bool DoPatterns(params object[] objects)
        {
            foreach (var pattern in EventPatterns)
            {
                if (pattern.Validation(objects))
                {
                    pattern.DoActions(objects);
                    return true;
                }
            }
            return false;
        }
    }
}
