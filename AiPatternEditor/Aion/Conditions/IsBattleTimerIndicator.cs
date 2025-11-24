using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsBattleTimerIndicator : ACondition
    {
        [DesignerEnum("Battle timer indicator", "Battle timer indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("btimer_indicator")]
        public BTimerIndicator BTimerIndicator { get; set; }
        public IsBattleTimerIndicator() : base("IsBattleTimerIndicator", "IsBattleTimerIndicator")
        {
        }
    }
}
