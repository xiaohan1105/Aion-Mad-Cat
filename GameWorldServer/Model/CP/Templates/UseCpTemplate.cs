using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.CP.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.CP.Templates
{
    public class UseCpTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("category")]
        public CPCategory Category;
        [XmlElement("cp_enchant_name")]
        public string EnchantName;
        [XmlElement("stat_value")]
        public byte StatValue;
        [XmlElement("cp_count_max")]
        public byte CountMax;
        [XmlElement("cp_cost")]
        public byte Cost;
        [XmlElement("cp_cost_adj")]
        public byte CostAdj;
        [XmlElement("pre_cond_id")]
        public int PreCondId;
        [XmlElement("pre_cond_enchant_count")]
        public byte PreCondEnchantCount;
        [XmlElement("pre_cond_min_pc_level")]
        public byte PreCondMinPcLevel;
        [XmlElement("additional_learn_skill")]
        public string AdditionalLearnSkill;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            EnchantName = Utility.Normalize(EnchantName);
            AdditionalLearnSkill = Utility.Normalize(AdditionalLearnSkill);
        }
    }
}
