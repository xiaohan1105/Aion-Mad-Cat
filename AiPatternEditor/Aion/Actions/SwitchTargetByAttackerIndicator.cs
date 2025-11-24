using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class SwitchTargetByAttackerIndicator : AAction
    {

        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public AttackerIndicator AttackerIndicator { get; set; }
        [DesignerInteger("percent_to_add", "percent_to_add", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "milli sec")]
        [XmlElement("percent_to_add")]
        public int PercentToAdd { get; set; }
        [DesignerInteger("points_to_add", "points_to_add", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "milli sec")]
        [XmlElement("points_to_add")]
        public int PointsToAdd { get; set; }
        [DesignerBoolean("restricted_range", "restricted_range", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("restricted_range")]
        public bool RestrictedRange { get; set; }
        public SwitchTargetByAttackerIndicator() : base("SwitchTargetByAttackerIndicator ", "SwitchTargetByAttackerIndicator")
        {

        }
    }
}
