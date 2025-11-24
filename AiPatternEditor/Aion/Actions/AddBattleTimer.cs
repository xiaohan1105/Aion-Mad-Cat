using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class AddBattleTimer : AAction
    {
        [DesignerEnum("Battle timer indicator", "Battle timer indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("btimer_indicator")]
        public BTimerIndicator BTimerIndicator { get; set; }
        [DesignerInteger("Delay time", "Delay Time", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Milli Sec")]
        [XmlElement("delay")]
        public int Delay { get; set; }
        public AddBattleTimer() : base("AddBattleTimer ", "AddBattleTimer")
        {

        }
    }
}
