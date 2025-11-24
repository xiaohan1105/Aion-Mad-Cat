using QuestCore.Templates.Actions;
using QuestCore.Templates.Conditions;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns
{
    public class EventPattern : IComparable<EventPattern>
    {
        [XmlElement("priority")]
        public short Priority;
        [XmlIgnore]
        public virtual List<ACondition> Conditions { get; set; }
        [XmlIgnore]
        public virtual List<AAction> Actions { get; set; }
        public void PostDeserialize()
        {
            foreach (var condition in Conditions)
            {
                condition.PostDeserialize();
            }
            foreach (var action in Actions)
            {
                action.PostDeserialize();
            }
        }
        public virtual bool Validation(params object[] objects)
        {
            foreach (var condition in Conditions)
            {
                if (!condition.Validation(objects))
                {
                    return false;
                }
            }
            return true;
        }
        public virtual void DoActions(params object[] objects)
        {
            foreach (var action in Actions)
            {
                action.DoAction(objects);
            }
        }
        public int CompareTo([AllowNull] EventPattern other)
        {
            return Priority.CompareTo(other.Priority);
        }
    }
}
