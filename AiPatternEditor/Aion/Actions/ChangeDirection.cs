using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class ChangeDirection : AAction
    {
        [DesignerByte("Direction", "Direction", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, byte.MaxValue, 1, "Dir")]
        [XmlElement("direction")]
        public byte Direction { get; set; }
        public ChangeDirection() : base("ChangeDirection ", "ChangeDirection")
        {

        }
    }
}
