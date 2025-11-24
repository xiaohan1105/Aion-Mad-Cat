using AiPatternEditor.Aion;
using AiPatternEditor.Nodes;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace AiPatternEditor.Events
{
    public abstract class AOnEvent : PatternSelector
    {
        [XmlElement("pattern")]
        public List<EventPattern> EventPatterns;
        public AOnEvent() : this(null, null)
        {

        }
        public AOnEvent(string label, string description) : base(label, description)
        {
            EventPatterns = new List<EventPattern>();
        }
    }
}
