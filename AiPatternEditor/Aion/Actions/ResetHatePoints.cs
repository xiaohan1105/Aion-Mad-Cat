using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class ResetHatePoints : AAction
    {
        [DesignerBoolean("is_except_most_hating", "is_except_most_hating", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("is_except_most_hating")]
        public bool IsExceptMostHating { get; set; }
        [DesignerBoolean("volatile_hatepoint_only", "volatile_hatepoint_only", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("volatile_hatepoint_only")]
        public bool VolatileHatepointOnly { get; set; }
        public ResetHatePoints() : base("ResetHatePoints ", "ResetHatePoints")
        {

        }
    }
}
