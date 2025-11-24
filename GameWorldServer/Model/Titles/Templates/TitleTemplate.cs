using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Titles.Templates
{
    public class TitleTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc;
        [XmlIgnore]
        public ClientStringTemplate Description;
        [XmlElement("title_race")]
        public byte Race;
        [XmlArray("bonus_attrs")]
        [XmlArrayItem("data")]
        public BonusAttr[] BonusAttrs;
        [XmlElement("title_location")]
        public string title_location;
        [XmlElement("title_priority")]
        public byte title_priority;
        [XmlElement("title_type")]
        public byte title_type;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
            Description = DataManager.Instance.Strings[Desc];
            if (BonusAttrs != null)
            {
                foreach (var bonus in BonusAttrs)
                {
                    bonus.PostDeserialize();
                }
            }
            else
                BonusAttrs = new BonusAttr[0];
        }
        public class BonusAttr
        {
            [XmlElement("bonus_attr")]
            public string m_bonusAttr;
            [XmlIgnore]
            public AStatFunction Function;
            public void PostDeserialize()
            {
                if (m_bonusAttr != null)
                {
                    string[] splittedAttr = m_bonusAttr.Split(' ');
                    StatType name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true);
                    int value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]);
                    bool percent = splittedAttr[1].Contains('%');

                    if (percent)
                        Function = new StatPercentFunction(name, value, true);
                    else
                        Function = new StatAddFunction(name, value, true);
                }
            }
        }
    }
}
