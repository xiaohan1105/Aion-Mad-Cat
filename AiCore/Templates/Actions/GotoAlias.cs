using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class GotoAlias : AAction
    {
        [DesignerString("Alias", "Alias", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("alias")]
        public string Alias { get; set; }
        [DesignerEnum("Move Type", "Move Type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("move_type")]
        public MoveType MoveType { get; set; }
    }
}
