using Common.Models;
using Common.Utilities;
using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates.Enchantment
{
    public class EnchantSkillBoost : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("enchant_prob_list")]
        [XmlArrayItem("data")]
        public EnchantProb[] EnchantLvlProbs;
        [XmlArray("enchant_skill_list")]
        [XmlArrayItem("data")]
        public EnchantSkill[] EnchantSkills;
        public void PostDeserialize()
        {
            foreach (var skill in EnchantSkills)
            {
                skill.PostDeserialize();
            }
            Array.Sort(EnchantSkills, new FuncComparer<EnchantSkill>((a, b) => a.Prob.CompareTo(b.Prob)));
        }
    }
    public class EnchantProb
    {
        [XmlElement("enchant_prob")]
        public short Prob;
    }
    public class EnchantSkill
    {
        [XmlElement("skill_group_name")]
        public string GroupName;
        [XmlElement("skill_prob")]
        public short Prob;
        public void PostDeserialize()
        {
            GroupName = Utility.Normalize(GroupName);
        }
    }
}
