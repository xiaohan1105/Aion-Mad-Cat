using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using Brainiac.Design.Nodes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class DecreaseIntvar : ACondition
    {
        [DesignerEnum("intvar_indicator", "intvar_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("intvar_indicator")]
        public IntvarIndicator IntvarIndicator { get; set; }
        [DesignerInteger("LowerBound", "LowerBound", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("lower_bound")]
        public int LowerBound { get; set; }
        [DesignerInteger("UpperBound", "UpperBound", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("upper_bound")]
        public int UpperBound { get; set; }
        [DesignerBoolean("BeTrueOnlyWhenHitTheBound", "BeTrueOnlyWhenHitTheBound", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("be_true_only_when_hit_the_bound")]
        public bool BeTrueOnlyWhenHitTheBound { get; set; }

        public DecreaseIntvar()
            : base("DecreaseIntvar", "DecreaseIntvar")

        {
        }
    }
}
