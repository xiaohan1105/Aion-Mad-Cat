using Brainiac.Design.Attributes;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion.Conditions
{
    public class IsTarget : ACondition
    {
        [DesignerString("who", "who", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("who")]
        public string WhoName { get; set; }

        public IsTarget() : base("IsTarget", "IsTarget")
        {
        }
    }
}
