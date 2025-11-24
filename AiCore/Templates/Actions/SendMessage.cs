using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class SendMessage : AAction
    {
        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator Target { get; set; }
        [DesignerInteger("message_type", "message_type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "id")]
        [XmlElement("message_type")]
        public int MessageType { get; set; }
        [DesignerString("param1", "param1", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("param1")]
        public string Param1 { get; set; }
        [DesignerString("param2", "param2", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("param2")]
        public string Param2 { get; set; }
        [DesignerString("param3", "param3", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("param3")]
        public string Param3 { get; set; }
        [DesignerEnum("param_obj", "param_obj", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("param_obj")]
        public TargetIndicator ParamObj { get; set; }

    }
}
