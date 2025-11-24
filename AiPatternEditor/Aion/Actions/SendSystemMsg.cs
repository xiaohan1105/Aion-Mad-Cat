using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class SendSystemMsg : AAction
    {
        [DesignerString("string_id", "string_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("string_id")]
        public string StringId { get; set; }
        public SendSystemMsg() : base("SendSystemMsg ", "SendSystemMsg")
        {

        }
    }
}
