using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates
{
    public class PetBuffTemplate : APetFunctionTemplate
    {
        [XmlElement("food_item")]
        public string FoodItem;
        [XmlElement("food_consume_count")]
        public long FoodConsumeCount = 1;
        [XmlElement("bonus_attr1")]
        public string m_bonusAttr1;
        [XmlElement("bonus_attr2")]
        public string m_bonusAttr2;
        [XmlElement("bonus_attr3")]
        public string m_bonusAttr3;
        [XmlElement("bonus_attr4")]
        public string m_bonusAttr4;
        [XmlElement("bonus_attr5")]
        public string m_bonusAttr5;
        [XmlElement("bonus_attr6")]
        public string m_bonusAttr6;
        [XmlElement("bonus_attr7")]
        public string m_bonusAttr7;
        [XmlElement("bonus_attr8")]
        public string m_bonusAttr8;
        [XmlElement("bonus_attr9")]
        public string m_bonusAttr9;
        [XmlElement("bonus_attr10")]
        public string m_bonusAttr10;
        [XmlElement("bonus_attr11")]
        public string m_bonusAttr11;
        [XmlElement("bonus_attr12")]
        public string m_bonusAttr12;
        [XmlIgnore]
        public List<SimpleBonus> Bonuses;
        public override void PostDeserialize()
        {
            base.PostDeserialize();
            Bonuses = new List<SimpleBonus>();
            string[] splittedAttr;
            if (m_bonusAttr1 != null)
            {
                splittedAttr = m_bonusAttr1.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr2 != null)
            {
                splittedAttr = m_bonusAttr2.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr3 != null)
            {
                splittedAttr = m_bonusAttr3.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr4 != null)
            {
                splittedAttr = m_bonusAttr4.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr5 != null)
            {
                splittedAttr = m_bonusAttr5.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr6 != null)
            {
                splittedAttr = m_bonusAttr6.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr7 != null)
            {
                splittedAttr = m_bonusAttr7.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr8 != null)
            {
                splittedAttr = m_bonusAttr8.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr9 != null)
            {
                splittedAttr = m_bonusAttr9.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr10 != null)
            {
                splittedAttr = m_bonusAttr10.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr11 != null)
            {
                splittedAttr = m_bonusAttr11.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr12 != null)
            {
                splittedAttr = m_bonusAttr12.Split(' ');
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
