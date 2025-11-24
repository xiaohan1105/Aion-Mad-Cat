using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using GameWorldServer.Model.Stats.Functions.Enchantment;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates.Enchantment
{
    public class EnchantAttr
    {
        [XmlElement("level")]
        public byte Level;
        [XmlElement("attr1")]
        public string m_attr1;
        [XmlElement("attr2")]
        public string m_attr2;
        [XmlElement("attr3")]
        public string m_attr3;
        [XmlElement("attr4")]
        public string m_attr4;
        [XmlElement("attr5")]
        public string m_attr5;
        [XmlElement("attr6")]
        public string m_attr6;
        [XmlElement("attr7")]
        public string m_attr7;
        [XmlElement("attr8")]
        public string m_attr8;
        [XmlElement("attr9")]
        public string m_attr9;
        [XmlElement("attr10")]
        public string m_attr10;
        #region Bonus
        [XmlIgnore]
        public List<AEnchantmentFunction> StatFunctions;
        #endregion
        public void PostDeserialize()
        {
            StatFunctions = new List<AEnchantmentFunction>();
            AddBonusFunction(m_attr1);
            AddBonusFunction(m_attr2);
            AddBonusFunction(m_attr3);
            AddBonusFunction(m_attr4);
            AddBonusFunction(m_attr5);
            AddBonusFunction(m_attr6);
            AddBonusFunction(m_attr7);
            AddBonusFunction(m_attr8);
            AddBonusFunction(m_attr9);
            AddBonusFunction(m_attr10);
        }

        private void AddBonusFunction(string attr)
        {
            if (attr != null)
            {
                string[] splitter = attr.Trim().Split(' ');//0 => name, 1 => value
                bool bonus = splitter[0].Contains("_O");
                bool percent = splitter[1].Contains("%");
                splitter[0] = splitter[0].Replace("_", "");
                splitter[1] = splitter[1].Replace("%", "");
                if (percent)
                    StatFunctions.Add(new EnchantmentPercentFunction(Enum.Parse<EnchantmentStatType>(splitter[0], true), int.Parse(splitter[1]), bonus));
                else
                    StatFunctions.Add(new EnchantmentAddFunction(Enum.Parse<EnchantmentStatType>(splitter[0], true), int.Parse(splitter[1]), bonus));
            }
        }
    }
}
