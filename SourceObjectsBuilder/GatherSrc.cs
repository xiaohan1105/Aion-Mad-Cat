using System.Collections.Generic;
using System.Xml.Serialization;

namespace SourceObjectsBuilder
{
    [XmlRoot("gather_srcs")]
    public class GatherSrcs
    {
        [XmlElement("gather_src")]
        public List<GatherSrc> Sources;
    }
    public class GatherSrc 
    {
        [XmlElement("id")]
        public string Id;
        [XmlElement("name")]
        public string Name;
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("category")]
        public string Category;
        [XmlElement("source_type")]
        public string SourceType;
        [XmlElement("source_color")]
        public string SourceColor;
        [XmlElement("source_upper")]
        public string SourceUpper;
        [XmlElement("harvestskill")]
        public string HarvestSkill;
        [XmlElement("skill_level")]
        public string SkillLevel;
        [XmlElement("char_level_limit")]
        public string CharLevelLimit;
        [XmlElement("required_item")]
        public string RequiredItem;
        [XmlElement("gather_delay_id")]
        public string GatherDelayId;
        [XmlElement("gather_delay")]
        public string GatherDelay;
        [XmlElement("check_type")]
        public string CheckType;
        [XmlElement("erase_value")]
        public string EraseValue;
        [XmlElement("material1")]
        public string Material1;
        [XmlElement("normal_rate1")]
        public string NormalRate1;
        [XmlElement("material2")]
        public string Material2;
        [XmlElement("normal_rate2")]
        public string NormalRate2;
        [XmlElement("material3")]
        public string Material3;
        [XmlElement("normal_rate3")]
        public string NormalRate3;
        [XmlElement("material4")]
        public string Material4;
        [XmlElement("normal_rate4")]
        public string NormalRate4;
        [XmlElement("material5")]
        public string Material5;
        [XmlElement("normal_rate5")]
        public string NormalRate5;
        [XmlElement("material6")]
        public string Material6;
        [XmlElement("normal_rate6")]
        public string NormalRate6;
        [XmlElement("material7")]
        public string Material7;
        [XmlElement("normal_rate7")]
        public string NormalRate7;
        [XmlElement("material8")]
        public string Material8;
        [XmlElement("normal_rate8")]
        public string NormalRate8;
        [XmlElement("extra_material1")]
        public string ExtraMaterial1;
        [XmlElement("extra_normal_rate1")]
        public string ExtraNormalRate1;
        [XmlElement("extra_material2")]
        public string ExtraMaterial2;
        [XmlElement("extra_normal_rate2")]
        public string ExtraNormalRate2;
        [XmlElement("extra_material3")]
        public string ExtraMaterial3;
        [XmlElement("extra_normal_rate3")]
        public string ExtraNormalRate3;
        [XmlElement("extra_material4")]
        public string ExtraMaterial4;
        [XmlElement("extra_normal_rate4")]
        public string ExtraNormalRate4;
        [XmlElement("extra_material5")]
        public string ExtraMaterial5;
        [XmlElement("extra_normal_rate5")]
        public string ExtraNormalRate5;
        [XmlElement("extra_material6")]
        public string ExtraMaterial6;
        [XmlElement("extra_normal_rate6")]
        public string ExtraNormalRate6;
        [XmlElement("extra_material7")]
        public string ExtraMaterial7;
        [XmlElement("extra_normal_rate7")]
        public string ExtraNormalRate7;
        [XmlElement("extra_material8")]
        public string ExtraMaterial8;
        [XmlElement("extra_normal_rate8")]
        public string ExtraNormalRate8;
        [XmlElement("harvest_count")]
        public string HarvestCount;
        [XmlElement("success_adj")]
        public string SuccessAdj;
        [XmlElement("failure_adj")]
        public string FailureAdj;
        [XmlElement("aerial_adj")]
        public string AerialAdj;
        [XmlElement("captcha_rate")]
        public string CaptchaRate;
    }
}
