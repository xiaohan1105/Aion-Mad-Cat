using AiCore.Brainiac.Nodes;
using Brainiac.Design.Attributes;
using Common.Brainiac.Base;
using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace AiCore.Templates
{
    public abstract class NpcAiPattern : EventBehavior, ITemplate
    {
        [XmlIgnore]
        public override int Id { get; set; }
        [DesignerString("Ai Pattern Name", "Ai Pattern Name", "CategoryBasic", DesignerProperty.DisplayMode.DisplayName, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("name")]
        public override string Name { get; set; }
        [XmlIgnore]
        public abstract EventHandlers EventHandlers { get; set; }
        protected NpcAiPattern() : base("")
        {
        }
        protected NpcAiPattern(string label) : base(label)
        {
            Name = label;
        }
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            EventHandlers.PostDeserialize();
        }
    }
}
