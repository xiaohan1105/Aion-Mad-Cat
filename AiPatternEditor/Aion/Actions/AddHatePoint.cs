using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class AddHatePoint : AAction
    {
        [DesignerEnum("target indicator", "target indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator Target { get; set; }
        [DesignerInteger("PointToAdd", "PointToAdd", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Point")]
        [XmlElement("point_to_add")]
        public int PointToAdd { get; set; }
        public AddHatePoint() : base("AddHatePoint ", "AddHatePoint")
        {

        }
    }
}
