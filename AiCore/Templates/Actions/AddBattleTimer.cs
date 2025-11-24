using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class AddBattleTimer : AAction
    {
        [DesignerEnum("Battle timer indicator", "Battle timer indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("btimer_indicator")]
        public virtual BTimerIndicator BTimerIndicator { get; set; }
        [DesignerInteger("Delay time", "Delay Time", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Milli Sec")]
        [XmlElement("delay")]
        public virtual int Delay { get; set; }
    }
}
