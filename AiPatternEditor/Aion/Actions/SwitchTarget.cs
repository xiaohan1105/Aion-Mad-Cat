using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class SwitchTarget : AAction
    {
        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator Target { get; set; }
        [DesignerNulleableInteger("percent_to_add", "percent_to_add", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "meter")]
        [XmlElement("percent_to_add")]
        public int? PercentToAdd { get; set; }
        [DesignerNulleableInteger("point_to_add", "point_to_add", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "meter")]
        [XmlElement("point_to_add")]
        public int? PointToAdd { get; set; }
        public SwitchTarget() : base("SwitchTarget ", "SwitchTarget")
        {

        }
    }
}
