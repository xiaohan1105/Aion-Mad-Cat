using Common.Models;
using Common.Utilities;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Luna.Templates
{
    public class LunaCostTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("free_turn")]
        public short FreeTurn;
        [XmlElement("price01")]
        public short? Price01;
        [XmlElement("price02")]
        public short? Price02;
        [XmlElement("price03")]
        public short? Price03;
        [XmlElement("price04")]
        public short? Price04;
        [XmlElement("price05")]
        public short? Price05;
        [XmlElement("price06")]
        public short? Price06;
        [XmlElement("price07")]
        public short? Price07;
        [XmlElement("price08")]
        public short? Price08;
        [XmlElement("price09")]
        public short? Price09;
        [XmlElement("price10")]
        public short? Price10;
        [XmlElement("price_type")]
        public bool PriceType;//0-1 1 => overloadable
        [XmlElement("price_increase")]
        public short PriceIncrease;
        [XmlElement("price_max_count")]
        public byte PriceMaxCount;
        [XmlElement("price_max_type")]
        public byte PriceMaxType;//0-1
        [XmlElement("reset_type")]
        public string ResetType;//Daily-Weekly TODO enum
        [XmlElement("type_value")]
        public string TypeValue;//mon-the-wed-thu-fri-sat-sun TODO enum
        [XmlElement("value")]
        public short Value;//900 => 9:00

        protected Dictionary<int, short> m_prices;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            m_prices = new Dictionary<int, short>();

            #region Prices
            if (Price01.HasValue)
                m_prices.Add(1, Price01.Value);
            if (Price02.HasValue)
                m_prices.Add(2, Price02.Value);
            if (Price03.HasValue)
                m_prices.Add(3, Price03.Value);
            if (Price04.HasValue)
                m_prices.Add(4, Price04.Value);
            if (Price05.HasValue)
                m_prices.Add(5, Price05.Value);
            if (Price06.HasValue)
                m_prices.Add(6, Price06.Value);
            if (Price07.HasValue)
                m_prices.Add(7, Price07.Value);
            if (Price08.HasValue)
                m_prices.Add(8, Price08.Value);
            if (Price09.HasValue)
                m_prices.Add(9, Price09.Value);
            if (Price10.HasValue)
                m_prices.Add(10, Price10.Value);
            #endregion
        }
        public short GetPrice(int turn)
        {
            if (m_prices.ContainsKey(turn)) return m_prices[turn];
            if (PriceType && m_prices.Count < turn) return (short)(m_prices[m_prices.Count] + PriceIncrease * (turn - FreeTurn));//TODO price_max_type
            return 0;
        }
    }
}
