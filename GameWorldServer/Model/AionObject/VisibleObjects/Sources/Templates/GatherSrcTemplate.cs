using Common.Utilities.Collections;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums;
using GameWorldServer.Model.Craft.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates
{
    public class GatherSrcTemplate : ASourceTemplate
    {
        [XmlElement("category")]
        public SourceCategory Category;
        [XmlElement("source_type")]
        public SourceType SourceType;
        [XmlElement("source_color")]
        public string SourceColor;
        [XmlElement("source_upper")]
        public float SourceUpper;
        [XmlElement("harvestskill")]
        public CombineSkill HarvestSkill;
        [XmlElement("skill_level")]
        public short SkillLevel;
        [XmlElement("char_level_limit")]
        public byte CharLevelLimit = 0;
        [XmlElement("required_item")]
        public string RequiredItem;
        [XmlElement("gather_delay_id")]
        public int GatherDelayId;
        [XmlElement("gather_delay")]
        public int GatherDelay;
        [XmlElement("check_type")]
        public GatherCheckType CheckType;
        [XmlElement("erase_value")]
        public long EraseValue;
        [XmlElement("material1")]
        public string Material1;
        [XmlElement("normal_rate1")]
        public int NormalRate1;
        [XmlElement("material2")]
        public string Material2;
        [XmlElement("normal_rate2")]
        public int NormalRate2;
        [XmlElement("material3")]
        public string Material3;
        [XmlElement("normal_rate3")]
        public int NormalRate3;
        [XmlElement("material4")]
        public string Material4;
        [XmlElement("normal_rate4")]
        public int NormalRate4;
        [XmlElement("material5")]
        public string Material5;
        [XmlElement("normal_rate5")]
        public int NormalRate5;
        [XmlElement("material6")]
        public string Material6;
        [XmlElement("normal_rate6")]
        public int NormalRate6;
        [XmlElement("material7")]
        public string Material7;
        [XmlElement("normal_rate7")]
        public int NormalRate7;
        [XmlElement("material8")]
        public string Material8;
        [XmlElement("normal_rate8")]
        public int NormalRate8;
        [XmlElement("extra_material1")]
        public string ExtraMaterial1;
        [XmlElement("extra_normal_rate1")]
        public int ExtraNormalRate1;
        [XmlElement("extra_material2")]
        public string ExtraMaterial2;
        [XmlElement("extra_normal_rate2")]
        public int ExtraNormalRate2;
        [XmlElement("extra_material3")]
        public string ExtraMaterial3;
        [XmlElement("extra_normal_rate3")]
        public int ExtraNormalRate3;
        [XmlElement("extra_material4")]
        public string ExtraMaterial4;
        [XmlElement("extra_normal_rate4")]
        public int ExtraNormalRate4;
        [XmlElement("extra_material5")]
        public string ExtraMaterial5;
        [XmlElement("extra_normal_rate5")]
        public int ExtraNormalRate5;
        [XmlElement("extra_material6")]
        public string ExtraMaterial6;
        [XmlElement("extra_normal_rate6")]
        public int ExtraNormalRate6;
        [XmlElement("extra_material7")]
        public string ExtraMaterial7;
        [XmlElement("extra_normal_rate7")]
        public int ExtraNormalRate7;
        [XmlElement("extra_material8")]
        public string ExtraMaterial8;
        [XmlElement("extra_normal_rate8")]
        public int ExtraNormalRate8;
        [XmlElement("harvest_count")]
        public byte HarvestCount;
        [XmlElement("success_adj")]
        public byte SuccessAdj;
        [XmlElement("failure_adj")]
        public byte FailureAdj;
        [XmlElement("aerial_adj")]
        public byte AerialAdj;
        [XmlElement("captcha_rate")]
        public int CaptchaRate;

        [XmlIgnore]
        public RandomList<string> Materials;
        [XmlIgnore]
        public RandomList<string> ExtraMaterials;
        public override void PostDeserialize()
        {
            base.PostDeserialize();
            Materials = new RandomList<string>();
            ExtraMaterials = new RandomList<string>();

            if (Material1 != null && NormalRate1 != 0) Materials.Add(Material1, NormalRate1);
            if (Material2 != null && NormalRate2 != 0) Materials.Add(Material2, NormalRate2);
            if (Material3 != null && NormalRate3 != 0) Materials.Add(Material3, NormalRate3);
            if (Material4 != null && NormalRate4 != 0) Materials.Add(Material4, NormalRate4);
            if (Material5 != null && NormalRate5 != 0) Materials.Add(Material5, NormalRate5);
            if (Material6 != null && NormalRate6 != 0) Materials.Add(Material6, NormalRate6);
            if (Material7 != null && NormalRate7 != 0) Materials.Add(Material7, NormalRate7);
            if (Material8 != null && NormalRate8 != 0) Materials.Add(Material8, NormalRate8);

            if (ExtraMaterial1 != null && ExtraNormalRate1 != 0) ExtraMaterials.Add(ExtraMaterial1, ExtraNormalRate1);
            if (ExtraMaterial2 != null && ExtraNormalRate2 != 0) ExtraMaterials.Add(ExtraMaterial2, ExtraNormalRate2);
            if (ExtraMaterial3 != null && ExtraNormalRate3 != 0) ExtraMaterials.Add(ExtraMaterial3, ExtraNormalRate3);
            if (ExtraMaterial4 != null && ExtraNormalRate4 != 0) ExtraMaterials.Add(ExtraMaterial4, ExtraNormalRate4);
            if (ExtraMaterial5 != null && ExtraNormalRate5 != 0) ExtraMaterials.Add(ExtraMaterial5, ExtraNormalRate5);
            if (ExtraMaterial6 != null && ExtraNormalRate6 != 0) ExtraMaterials.Add(ExtraMaterial6, ExtraNormalRate6);
            if (ExtraMaterial7 != null && ExtraNormalRate7 != 0) ExtraMaterials.Add(ExtraMaterial7, ExtraNormalRate7);
            if (ExtraMaterial8 != null && ExtraNormalRate8 != 0) ExtraMaterials.Add(ExtraMaterial8, ExtraNormalRate8);
        }
    }
}
