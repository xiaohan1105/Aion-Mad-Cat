using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class HasAttackDamageFlag : ACondition
    {
        [DesignerString("DamageFlag", "DamageFlag", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("damage_flag")]
        public virtual string DamageFlag { get; set; }//Dodge, Parry, Critical etc...

    }
}
