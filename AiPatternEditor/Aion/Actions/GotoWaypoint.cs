using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class GotoWaypoint : AAction
    {
        [DesignerByte("waypoint", "waypoint", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 2, 1, "Point")]
        [XmlElement("waypoint")]
        public byte Waypoint { get; set; }
        [DesignerEnum("move_type", "move_type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("move_type")]
        public MoveType MoveType { get; set; }
        public GotoWaypoint() : base("GotoWaypoint ", "GotoWaypoint")
        {

        }
    }
}
