using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.Stats.Enums;
using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Stats.Templates
{
    public class HighdevaFirstStatTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("stat1_name")]
        public string m_stat1Name;
        [XmlIgnore]
        public StatType Stat1Name;

        [XmlElement("stat1_a")]
        public int m_stat1_a;

        [XmlElement("stat1_b")]
        public int m_stat1_b;

        [XmlElement("stat2_name")]
        public string m_stat2Name;
        [XmlIgnore]
        public StatType Stat2Name;

        [XmlElement("stat2_a")]
        public int m_stat2_a;

        [XmlElement("stat2_b")]
        public int m_stat2_b;

        [XmlElement("stat3_name")]
        public string m_stat3Name;
        [XmlIgnore]
        public StatType Stat3Name;

        [XmlElement("stat3_a")]
        public int m_stat3_a;

        [XmlElement("stat3_b")]
        public int m_stat3_b;

        [XmlElement("stat4_name")]
        public string m_stat4Name;
        [XmlIgnore]
        public StatType Stat4Name;

        [XmlElement("stat4_a")]
        public int m_stat4_a;

        [XmlElement("stat4_b")]
        public int m_stat4_b;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Enum.TryParse(m_stat1Name, true, out Stat1Name);
            Enum.TryParse(m_stat2Name, true, out Stat2Name);
            Enum.TryParse(m_stat3Name, true, out Stat3Name);
            Enum.TryParse(m_stat4Name, true, out Stat4Name);
        }
        public int GetStatValue(StatType stat, int bonusPoint, int point)
        {
            if (Stat1Name == stat) return (m_stat1_a / (m_stat1_b + point)) * point;
            if (Stat2Name == stat) return (m_stat2_a / (m_stat2_b + point)) * point;
            if (Stat3Name == stat) return (m_stat3_a / (m_stat3_b + point)) * point;
            if (Stat4Name == stat) return (m_stat4_a / (m_stat4_b + point)) * point;
            return point;
        }
    }
}
