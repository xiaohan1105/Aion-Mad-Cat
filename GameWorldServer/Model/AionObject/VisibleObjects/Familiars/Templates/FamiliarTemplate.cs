using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Templates;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates
{
    public class FamiliarTemplate : IVisibleObjectTemplate, ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("fgroup_set")]
        public string FamiliarGroupSet;
        [XmlElement("tier_grade")]
        public FamiliarTierGrade TierGrade;
        [XmlElement("star_grade")]
        public byte StarGrade;
        [XmlElement("is_only_feeds")]
        public bool IsOnlyFeeds;
        [XmlElement("use_func_option")]
        public bool UseFuncOption;
        [XmlElement("authorize_grade")]
        public bool AuthorizeGrade;
        [XmlElement("physical_bonus_attr1")]
        public string m_physicalBonusAttr1;
        [XmlElement("physical_bonus_attr2")]
        public string m_physicalBonusAttr2;
        [XmlElement("physical_bonus_attr3")]
        public string m_physicalBonusAttr3;
        [XmlElement("physical_bonus_attr4")]
        public string m_physicalBonusAttr4;
        [XmlElement("magical_bonus_attr1")]
        public string m_magicalBonusAttr1;
        [XmlElement("magical_bonus_attr2")]
        public string m_magicalBonusAttr2;
        [XmlElement("magical_bonus_attr3")]
        public string m_magicalBonusAttr3;
        [XmlElement("magical_bonus_attr4")]
        public string m_magicalBonusAttr4;
        [XmlElement("usefskill01_energy")]
        public short UseFamiliarSkill01Energy;
        [XmlElement("usefskill02_energy")]
        public short UseFamiliarSkill02Energy;
        [XmlElement("fskill01")]
        public string FamiliarSkill01;
        [XmlElement("fskill02")]
        public string FamiliarSkill02;
        [XmlElement("bound_radius")]
        public BoundRadius BoundRadius;
        [XmlElement("max_growth_value")]
        public int MaxGrowthValue;
        [XmlElement("growth_pt")]
        public int GrowthPoint;
        [XmlElement("growth_cost")]
        public int GrowthCost;
        [XmlElement("evolve_item")]
        public string EvolveItem;
        [XmlElement("evolve_item_num")]
        public long EvolveItemNum;
        [XmlElement("evolve_cost")]
        public long EvolveCost;
        [XmlElement("skill_point_rate_from_exp")]//TODO 7.x
        public long SkillPointRateFromExp;
        [XmlElement("skill_point_from_pc_kill")]//TODO 7.x
        public long SkillPointFromPcKill;
        [XmlElement("skill_point_max")]//TODO 7.x
        public long SkillPointMax;
        [XmlElement("growth_point_rate_from_exp")]//TODO 7.x
        public long GrowthPointRateFromExp;
        [XmlElement("growth_point_from_pc_kill")]//TODO 7.x
        public long GrowthPointFromPcKill;
        [XmlIgnore]
        public List<SimpleBonus> Bonuses;
        public int ModelId => Id;
        public int NameId => m_nameId;
        protected int m_nameId;
        public void PostDeserialize()
        {
            Bonuses = new List<SimpleBonus>();
            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
            if (Desc != null && DataManager.Instance.Strings.Contains(Desc))
            {
                m_nameId = DataManager.Instance.Strings[Desc].Id;
            }
            else if (Desc != null)
            {
                Log.Warn($"{Id} Not found desc by name: {Desc}");
            }
            FamiliarGroupSet = Utility.Normalize(FamiliarGroupSet);

            string[] splittedAttr;
            #region Physical bonuses
            if (m_physicalBonusAttr1 != null)
            {
                splittedAttr = m_physicalBonusAttr1.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_physicalBonusAttr2 != null)
            {
                splittedAttr = m_physicalBonusAttr2.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_physicalBonusAttr3 != null)
            {
                splittedAttr = m_physicalBonusAttr3.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_physicalBonusAttr4 != null)
            {
                splittedAttr = m_physicalBonusAttr4.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            #endregion
            #region Magical Bonuses
            if (m_magicalBonusAttr1 != null)
            {
                splittedAttr = m_magicalBonusAttr1.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_magicalBonusAttr2 != null)
            {
                splittedAttr = m_magicalBonusAttr2.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_magicalBonusAttr3 != null)
            {
                splittedAttr = m_magicalBonusAttr3.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_magicalBonusAttr4 != null)
            {
                splittedAttr = m_magicalBonusAttr4.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            #endregion

            FamiliarSkill01 = Utility.Normalize(FamiliarSkill01);
            FamiliarSkill02 = Utility.Normalize(FamiliarSkill02);

            EvolveItem = Utility.Normalize(EvolveItem);
        }
    }
}
