using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class Despawn : AAction
    {
        [DesignerEnum("spawn_id", "spawn_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("spawn_id")]
        public SpawnId SpawnId { get; set; }
    }
}
