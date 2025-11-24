using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class TeleportTarget : AAction
    {
        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator Target { get; set; }
        [DesignerFloat("x", "x", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0f, 4096, 0.001f, 3, "meter")]
        [XmlElement("x")]
        public float X { get; set; }
        [DesignerFloat("y", "y", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0f, 4096, 0.001f, 3, "meter")]
        [XmlElement("y")]
        public float Y { get; set; }
        [DesignerFloat("z", "z", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0f, 4096, 0.001f, 3, "meter")]
        [XmlElement("z")]
        public float Z { get; set; }
        [DesignerShort("dir", "dir", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 360, 1, "deg")]
        [XmlElement("dir")]
        public short Dir { get; set; }
        [DesignerBoolean("ShowFx", "ShowFx", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("showfx")]
        public bool ShowFx { get; set; }
        public TeleportTarget() : base("TeleportTarget ", "TeleportTarget")
        {

        }
    }
}
