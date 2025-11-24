using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsUserLevel : ACondition
    {
        [DesignerEnum("user", "user", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("user")]
        public virtual UserIndicator User { get; set; }
        [DesignerByte("level_min", "level_min", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 1, 100, 1, "Level")]
        [XmlElement("level_min")]
        public virtual byte LevelMin { get; set; }
        [DesignerByte("level_max", "level_max", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 1, 100, 1, "Level")]
        [XmlElement("level_max")]
        public virtual byte LevelMax { get; set; }

    }
}
