using System.Xml.Serialization;

namespace QuestCore.Templates.Actions
{
    public class SetSection : AAction
    {
        [XmlElement("index")]
        public virtual byte? Index { get; set; }
        [XmlElement("value")]
        public virtual byte Value { get; set; }
    }
}
