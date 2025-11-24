using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class HasAttackDamageFlag : ACondition
    {
        [DesignerString("DamageFlag", "DamageFlag", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("damage_flag")]
        public string DamageFlag { get; set; }
        public HasAttackDamageFlag() : base("HasAttackDamageFlag", "HasAttackDamageFlag")
        {
        }
    }
}
