using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class SetConditionSpawnVariable : AAction
    {
        [DesignerString("string", "string", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("string")]
        public string ValueName { get; set; }
        [DesignerInteger("set", "set", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("set")]
        public int set { get; set; }
        [DesignerInteger("modify", "modify", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("modify")]
        public int modify { get; set; }
        public SetConditionSpawnVariable() : base("SetConditionSpawnVariable ", "SetConditionSpawnVariable")
        {

        }
    }
}
