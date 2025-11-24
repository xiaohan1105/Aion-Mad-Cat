using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class TestProbability : ACondition
    {
        [DesignerByte("percent", "percent", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 100, 1, "perc")]
        [XmlElement("percent")]
        public virtual byte Percent { get; set; }
    }
}
