using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class FleeFrom : AAction
    {
        [DesignerEnum("target indicator", "target indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator Target { get; set; }
        [DesignerInteger("Seconds", "Seconds", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Sec")]
        [XmlElement("seconds")]
        public int Seconds { get; set; }
        [DesignerBoolean("PushState", "PushState", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("push_state")]
        public virtual bool PushState { get; set; }
        public FleeFrom() : base("FleeFrom", "FleeFrom")
        {

        }
    }
}
