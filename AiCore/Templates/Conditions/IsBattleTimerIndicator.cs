using AiCore;
using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsBattleTimerIndicator : ACondition
    {
        [DesignerEnum("Battle timer indicator", "Battle timer indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("btimer_indicator")]
        public virtual BTimerIndicator BTimerIndicator { get; set; }
    }
}
