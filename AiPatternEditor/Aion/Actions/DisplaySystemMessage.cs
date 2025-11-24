using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class DisplaySystemMessage : AAction
    {
        [DesignerString("string_id", "string_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("string_id")]
        public string StringId { get; set; }
        [DesignerString("area_name", "area_name", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("area_name")]
        public string AreaName { get; set; }
        [DesignerString("string_param1", "string_param1", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("string_param1")]
        public string Param1 { get; set; }
        [DesignerString("string_param2", "string_param2", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("string_param2")]
        public string Param2 { get; set; }
        [DesignerString("string_param3", "string_param3", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("string_param3")]
        public string Param3 { get; set; }
        public DisplaySystemMessage() : base("DisplaySystemMessage ", "DisplaySystemMessage")
        {

        }
    }
}
