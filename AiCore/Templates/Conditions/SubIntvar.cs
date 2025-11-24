using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class SubIntvar : ACondition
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
        [DesignerInteger("var_to_sub", "var_to_sub", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("var_to_sub")]
        public int VarToSub { get; set; }

    }
}
