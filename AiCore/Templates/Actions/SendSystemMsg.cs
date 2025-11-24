using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class SendSystemMsg : AAction
    {
        [DesignerString("string_id", "string_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("string_id")]
        public virtual string StringId { get; set; }
    }
}
