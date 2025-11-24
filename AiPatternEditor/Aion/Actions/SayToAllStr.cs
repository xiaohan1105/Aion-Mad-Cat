using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class SayToAllStr : AAction
    {
        [DesignerString("string", "string", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("string")]
        public string ClientStringName { get; set; }
        public SayToAllStr() : base("SayToAllStr ", "SayToAllStr")
        {

        }
    }
}
