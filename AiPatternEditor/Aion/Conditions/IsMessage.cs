using Brainiac.Design.Attributes;
using Brainiac.Design.Nodes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsMessage : ACondition
    {
        [DesignerInteger("MessageType", "MessageType", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "id")]
        [XmlElement("message_type")]
        public int MessageType { get; set; }
        public IsMessage() 
            : base("IsMessage", "IsMessage")

        {
        }
    }
}
