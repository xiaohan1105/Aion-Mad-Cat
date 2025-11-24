using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class DespawnByNameId : AAction
    {
        [DesignerString("target_npc_nameid", "target_npc_nameid", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("target_npc_nameid")]
        public string TargetNpcNameid { get; set; }
        [DesignerInteger("bound_radius", "bound_radius", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("bound_radius")]
        public int BoundRadius { get; set; }
        [DesignerByte("max_count", "max_count", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, byte.MaxValue, 1, "")]
        [XmlElement("max_count")]
        public virtual int MaxCount { get; set; }
    }
}