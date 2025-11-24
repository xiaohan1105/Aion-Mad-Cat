using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsDistanceShorterThan : ACondition
    {
        [DesignerEnum("who", "who", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("who")]
        public TargetIndicator Who { get; set; }
        [DesignerShort("distance", "distance", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, short.MaxValue, 1, "meter")]
        [XmlElement("distance")]
        public short Distance { get; set; }

        public IsDistanceShorterThan()
            : base("IsDistanceShorterThan", "IsDistanceShorterThan")

        {
        }
    }
}
