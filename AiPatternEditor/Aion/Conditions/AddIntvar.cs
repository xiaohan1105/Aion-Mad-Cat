using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using Brainiac.Design.Nodes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class AddIntvar : ACondition
    {
        [DesignerEnum("intvar_indicator", "intvar_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("intvar_indicator")]
        public IntvarIndicator IntvarIndicator { get; set; }
        [DesignerInteger("LowerBound", "LowerBound", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("lower_bound")]
        public int LowerBound { get; set; }
        [DesignerInteger("upper_bound", "upper_bound", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("upper_bound")]
        public int UpperBound { get; set; }
        [DesignerBoolean("be_true_only_when_hit_the_bound", "be_true_only_when_hit_the_bound", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("be_true_only_when_hit_the_bound")]
        public bool BeTrueOnlyWhenHitTheBound { get; set; }
        [DesignerInteger("var_to_add", "var_to_add", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("var_to_add")]
        public int VarToAdd { get; set; }
        public AddIntvar()
            : base("AddIntvar", "AddIntvar")

        {
        }
    }
}
