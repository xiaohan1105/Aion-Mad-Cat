using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class GotoAlias : AAction
    {
        [DesignerString("alias", "alias", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("alias")]
        public string Alias { get; set; }
        [DesignerEnum("move_type", "move_type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("move_type")]
        public MoveType MoveType { get; set; }
        public GotoAlias() : base("GotoAlias ", "GotoAlias")
        {

        }
    }
}
