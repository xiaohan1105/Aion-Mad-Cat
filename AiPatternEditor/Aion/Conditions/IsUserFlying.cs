using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsUserFlying : ACondition
    {
        [DesignerEnum("user", "user", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("user")]
        public UserIndicator User { get; set; }
        public IsUserFlying()
            : base("IsUserFlying", "IsUserFlying")

        {
        }
    }
}
