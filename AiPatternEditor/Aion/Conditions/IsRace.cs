using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsRace : ACondition
    {
        [DesignerEnum("from", "from", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("from")]
        public TargetIndicator From { get; set; }
        [DesignerString("race_type", "race_type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("race_type")]
        public string RaceType { get; set; }

        public IsRace()
            : base("IsRace", "IsRace")

        {
        }
    }
}
