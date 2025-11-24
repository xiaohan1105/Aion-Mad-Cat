using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class ControlDoor : AAction
    {
        [DesignerUShort("Door Id", "Door Id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, ushort.MaxValue, 1, "id")]
        [XmlElement("id")]
        public ushort DoorId { get; set; }
        [DesignerByte("Method", "Method", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 2, 1, "Point")]
        [XmlElement("method")]
        public byte Method { get; set; }//0,1,2
    }
}
