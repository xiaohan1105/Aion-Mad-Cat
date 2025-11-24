using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsUserClass : ACondition
    {
        [DesignerEnum("user", "user", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("user")]
        public UserIndicator User { get; set; }
        [DesignerEnum("class", "class", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("class")]
        public ClassIndicator Class { get; set; }

        public IsUserClass()
            : base("IsUserClass", "IsUserClass")

        {
        }
    }
}
