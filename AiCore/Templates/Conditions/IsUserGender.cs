using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsUserGender : ACondition
    {
        [DesignerEnum("user", "user", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("user")]
        public UserIndicator User { get; set; }
        [DesignerString("gender", "gender", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("gender")]
        public GenderIndicator Gender { get; set; }

    }
}
