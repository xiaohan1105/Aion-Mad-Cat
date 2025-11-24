using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class PolishBonusSetlist : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("random_attr_group_list")]
        [XmlArrayItem("data")]
        public RandomAttrGroup[] RandomAttrGroups;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            foreach (var group in RandomAttrGroups)
            {
                group.PostDeserialize();
            }
        }
    }
    public class RandomAttrGroup
    {
        [XmlElement("attr_group_id")]
        public byte AttrGroupId;
        /// <summary>
        /// 0 -> 10000
        /// </summary>
        [XmlElement("prob")]
        public short Prob;
        [XmlElement("random_attr1")]
        public string RandomAttr1;
        [XmlElement("random_attr2")]
        public string RandomAttr2;
        [XmlElement("random_attr3")]
        public string RandomAttr3;
        [XmlElement("random_attr4")]
        public string RandomAttr4;
        [XmlElement("random_attr5")]
        public string RandomAttr5;
        [XmlElement("random_attr6")]
        public string RandomAttr6;
        [XmlElement("random_attr7")]
        public string RandomAttr7;
        [XmlElement("random_attr8")]
        public string RandomAttr8;
        [XmlIgnore]
        public List<SimpleBonus> Bonuses;
        public void PostDeserialize()
        {
            Bonuses = new List<SimpleBonus>();
            string[] splittedAttr;
            if (RandomAttr1 != null)
            {
                splittedAttr = RandomAttr1.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (RandomAttr2 != null)
            {
                splittedAttr = RandomAttr2.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (RandomAttr3 != null)
            {
                splittedAttr = RandomAttr3.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (RandomAttr4 != null)
            {
                splittedAttr = RandomAttr4.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (RandomAttr5 != null)
            {
                splittedAttr = RandomAttr5.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (RandomAttr6 != null)
            {
                splittedAttr = RandomAttr6.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (RandomAttr7 != null)
            {
                splittedAttr = RandomAttr7.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (RandomAttr8 != null)
            {
                splittedAttr = RandomAttr8.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
        }
    }
}
