using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class TeleportTargetAlias : AAction
    {
        [DesignerEnum("Battle timer indicator", "Battle timer indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator Target { get; set; }
        [DesignerString("Alias", "Alias", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("alias")]
        public string Alias { get; set; }
        [DesignerBoolean("ShowFx", "ShowFx", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("showfx")]
        public bool ShowFx { get; set; }
    }
}
