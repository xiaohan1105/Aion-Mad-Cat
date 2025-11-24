using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class TestProbability : ACondition
    {
        [DesignerByte("percent", "percent", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 100, 1, "perc")]
        [XmlElement("percent")]
        public byte Percent { get; set; }

        public TestProbability()
            : base("TestProbability", "TestProbability")

        {
        }
    }
}
