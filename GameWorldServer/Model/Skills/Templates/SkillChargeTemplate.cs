using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.Skills.Enums;
using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Skills.Templates
{
    public class SkillChargeTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("min_charge_time")]
        public int MinChargeTime;
        [XmlElement("charge_time_bonus_type")]
        public string m_chargeTimeBonusType;
        [XmlIgnore]
        public SkillType ChargeTimeBonusType;
        [XmlElement("skill_name1")]
        public string SkillName1;
        [XmlElement("charge_time1")]
        public ushort ChargeTime1;
        [XmlElement("skill_name2")]
        public string SkillName2;
        [XmlElement("charge_time2")]
        public ushort ChargeTime2;
        [XmlElement("skill_name3")]
        public string SkillName3;
        [XmlElement("charge_time3")]
        public ushort ChargeTime3;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Enum.TryParse(m_chargeTimeBonusType, true, out ChargeTimeBonusType);
            SkillName1 = Utility.Normalize(SkillName1);
            SkillName2 = Utility.Normalize(SkillName2);
            SkillName3 = Utility.Normalize(SkillName3);
        }
    }
}
