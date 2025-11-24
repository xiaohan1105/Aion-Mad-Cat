using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class SetIdleTimer : AAction
    {
        [DesignerInteger("delay", "delay", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "milli sec")]
        [XmlElement("delay")]
        public int Delay { get; set; }
        public SetIdleTimer() : base("SetIdleTimer ", "SetIdleTimer")
        {

        }
    }
}
