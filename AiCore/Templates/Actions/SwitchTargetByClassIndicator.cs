using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class SwitchTargetByClassIndicator : AAction
    {
        [DesignerEnum("target_class", "target_class", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target_class")]
        public ClassIndicator TargetClass { get; set; }
        [DesignerInteger("percent_to_add", "percent_to_add", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "milli sec")]
        [XmlElement("percent_to_add")]
        public int PercentToAdd { get; set; }
        [DesignerInteger("point_to_add", "point_to_add", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "milli sec")]
        [XmlElement("point_to_add")]
        public int PointToAdd { get; set; }
        [DesignerBoolean("restricted_range", "restricted_range", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("restricted_range")]
        public virtual bool RestrictedRange { get; set; }
    }
}
