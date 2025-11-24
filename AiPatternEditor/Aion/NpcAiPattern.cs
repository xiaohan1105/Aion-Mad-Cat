using AiPatternEditor.Nodes;
using Brainiac.Design.Attributes;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace AiPatternEditor.Aion
{
    [XmlRoot("npc_ai_patterns")]
    public class NpcAiPatterns
    {
        [XmlElement("npc_ai_pattern")]
        public List<NpcAiPattern> Patterns;
        public NpcAiPatterns()
        {
            Patterns = new List<NpcAiPattern>();
        }
    }
    [XmlRoot("npc_ai_pattern")]
    public class NpcAiPattern : EventBehavior
    {
        [XmlElement("name", Order = 1)]
        public string _name;
        /// <summary>
        /// The filename of the behaviour.
        /// </summary>
        [DesignerString("Ai Pattern Name", "Ai Pattern Name", "CategoryBasic", DesignerProperty.DisplayMode.DisplayName, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlIgnore]
        public override string Name { get => _name; set => _name = value; }
        [DesignerString("Base Ai Pattern Name", "Base Ai Pattern Name", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlAttribute("base")]
        public string Base { get; set; }
        [XmlElement("event_handlers", Order = 2)]
        public EventHandlers EventHandlers;

        public NpcAiPattern() : base("")
        {
        }
        public NpcAiPattern(string name) : base(name)
        {
            _name = name;
            EventHandlers = new EventHandlers();
        }
    }
}
