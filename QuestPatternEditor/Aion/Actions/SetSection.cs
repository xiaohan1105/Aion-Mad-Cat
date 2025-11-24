using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion.Actions
{
    public class SetSection : AAction
    {
        [DesignerNulleableByte("index", "index", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, byte.MaxValue, 1, "index")]
        [XmlElement("index")]
        public byte? Index { get; set; }
        [DesignerByte("value", "value", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, byte.MaxValue, 1, "value")]
        [XmlElement("value")]
        public byte Value { get; set; }
        public SetSection() : base("SetSection", "SetSection")
        {

        }
    }
}
