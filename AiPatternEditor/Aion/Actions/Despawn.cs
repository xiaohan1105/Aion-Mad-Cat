using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class Despawn : AAction
    {
        [DesignerEnum("spawn_id", "spawn_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("spawn_id")]
        public SpawnId SpawnId { get; set; }
        public Despawn() : base("Despawn ", "Despawn")
        {

        }
    }
}
