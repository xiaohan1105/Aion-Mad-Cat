using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class GotoWaypoint : AAction
    {
        [DesignerByte("waypoint", "waypoint", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 2, 1, "Point")]
        [XmlElement("waypoint")]
        public virtual byte Waypoint { get; set; } = 0;
        [DesignerEnum("move_type", "move_type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("move_type")]
        public virtual MoveType MoveType { get; set; } = MoveType.MovetypeNotSpecified;
    }
}
