using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class ControlDoor : AAction
    {
        [DesignerUShort("door id", "door id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, ushort.MaxValue, 1, "id")]
        [XmlElement("id")]
        public ushort Id { get; set; }
        [DesignerByte("method", "method", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 2, 1, "Point")]
        [XmlElement("method")]
        public byte Method { get; set; }//0,1,2
        public ControlDoor() : base("ControlDoor ", "ControlDoor")
        {

        }
    }
}
