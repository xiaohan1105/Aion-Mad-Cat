using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Skills.Templates;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates.Enchantment
{
    public class ExceedSkillSet : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("enchant_skill_01")]
        public string EnchantSkill_01;
        [XmlElement("enchant_skill_02")]
        public string EnchantSkill_02;
        [XmlElement("enchant_skill_03")]
        public string EnchantSkill_03;
        [XmlIgnore]
        public SkillTemplate EnchantSkill01Template;
        [XmlIgnore]
        public SkillTemplate EnchantSkill02Template;
        [XmlIgnore]
        public SkillTemplate EnchantSkill03Template;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            EnchantSkill_01 = Utility.Normalize(EnchantSkill_01);
            EnchantSkill_02 = Utility.Normalize(EnchantSkill_02);
            EnchantSkill_03 = Utility.Normalize(EnchantSkill_03);

            EnchantSkill01Template = DataManager.Instance.SkillTemplates[EnchantSkill_01];
            EnchantSkill02Template = DataManager.Instance.SkillTemplates[EnchantSkill_02];
            EnchantSkill03Template = DataManager.Instance.SkillTemplates[EnchantSkill_03];
        }
    }
}
