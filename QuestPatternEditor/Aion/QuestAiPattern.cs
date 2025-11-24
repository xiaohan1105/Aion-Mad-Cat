using AionPlugin.Nodes;
using Brainiac.Design.Attributes;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion
{
    [XmlRoot("quest_ai_patterns")]
    public class QuestAiPatterns
    {
        [XmlElement("quest_ai_pattern")]
        public List<QuestAiPattern> Patterns;
        public QuestAiPatterns()
        {
            Patterns = new List<QuestAiPattern>();
        }
    }
    [XmlRoot("quest_ai_pattern")]
    public class QuestAiPattern : EventBehavior
    {
        [DesignerInteger("Quest Id", "Quest Id", "CategoryBasic", DesignerProperty.DisplayMode.DisplayName, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Id")]
        [XmlElement("id", Order = 1)]
        public int QuestId { get; set; }
        [XmlElement("name", Order = 2)]
        public string _name;
        /// <summary>
        /// The filename of the behaviour.
        /// </summary>
        [DesignerString("Ai Pattern Name", "Ai Pattern Name", "CategoryBasic", DesignerProperty.DisplayMode.DisplayName, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlIgnore]
        public override string Name { get => _name; set => _name = value; }
        [XmlElement("event_handlers", Order = 3)]
        public EventHandlers EventHandlers;
        
        public QuestAiPattern() : base("")
        {
        }
        public QuestAiPattern(string name) : base(name)
        {
            _name = name;
            EventHandlers = new EventHandlers();
        }
    }
}
