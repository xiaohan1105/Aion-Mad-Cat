using AiCore;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsMessage : ACondition
    {
        [DesignerInteger("MessageType", "MessageType", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "id")]
        [XmlElement("message_type")]
        public virtual int MessageType { get; set; }
    }
}
