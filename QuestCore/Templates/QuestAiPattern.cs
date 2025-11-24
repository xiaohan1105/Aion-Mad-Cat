using Common.Models;
using Common.Utilities;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestCore.Templates
{
    public abstract class QuestAiPattern : IQuestAiPattern, ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlIgnore]
        public abstract EventHandlers EventHandlers { get; set; }
        public virtual void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            EventHandlers.PostDeserialize(this);
        }
    }
}
