using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsWaypointIndex : ACondition
    {
        [DesignerShort("index", "index", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, short.MaxValue, 1, "index")]
        [XmlElement("index")]
        public virtual short Index { get; set; }
    }
}
