using AiCore.Brainiac.Nodes;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace AiCore.Templates.Events
{
    public abstract class AOnEvent : PatternSelector
    {
        #region Properties
        [XmlIgnore]
        public virtual List<EventPattern> EventPatterns { get; set; }
        #endregion
        protected AOnEvent(string label, string description) : base(label, description)
        {
        }
        public virtual void PostDeserialize() 
        {
            EventPatterns.Sort();
            foreach (var eventP in EventPatterns)
            {
                eventP.PostDeserialize();
            }
        }

        public override bool Equals(object obj)
        {
            return obj is AOnEvent @event &&
                   _label == @event._label;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_label);
        }
    }
}
