using QuestConverter.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestConverter.Patterns
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public class QuestAiPattern
    {
        [XmlElement("id")]
        public int Id;
        [XmlElement("name")]
        public string Name;
        [XmlElement("event_handlers")]
        public EventHandlers EventHandlers;
    }
}
