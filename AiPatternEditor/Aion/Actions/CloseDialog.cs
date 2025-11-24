using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class CloseDialog : AAction
    {
        [DesignerEnum("User indicator", "User indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("user")]
        public UserIndicator User { get; set; }
        public CloseDialog() : base("CloseDialog ", "CloseDialog")
        {

        }
    }
}
