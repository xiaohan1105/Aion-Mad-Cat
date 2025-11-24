using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class GotoNextWaypoint : AAction
    {
        [DesignerEnum("move_type", "move_type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("move_type")]
        public virtual MoveType Type { get; set; }
    }
}
