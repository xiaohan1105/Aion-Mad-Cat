using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Trade.Templates
{
    public class NpcGoodsList : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("salestime_table_name")]
        public string SalestimeTableName;
        [XmlElement("sales_clear_turn")]
        public short SalesClearTurn = 0;
        [XmlElement("sales_clear_interval")]
        public short SalesClearInterval = 0;
        [XmlElement("use_category")]
        public byte UseCategory = 0;
        [XmlElement("sales_server")]
        public byte SalesServer;
        [XmlArray("goods_list")]
        [XmlArrayItem("data")]
        public GoodsItem[] Items;
        [XmlIgnore]
        public readonly List<GoodsItem> LimitedItems = new List<GoodsItem>();
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (Items != null)
            {
                foreach (var item in Items)
                {
                    item.PostDeserialize();
                    if (item.SellLimit != 0 || item.BuyLimit != 999)
                        LimitedItems.Add(item);
                }
            }
        }

        public class GoodsItem
        {
            [XmlElement("item")]
            public string Item;
            [XmlIgnore]
            public int ItemId = 0;
            [XmlElement("sell_limit")]
            public short SellLimit = 0;
            [XmlElement("buy_limit")]
            public short BuyLimit = 999;
            public void PostDeserialize()
            {
                Item = Utility.Normalize(Item);
                ItemId = DataManager.Instance.ItemTemplates[Item]?.Id ?? 0;
            }
        }
    }
}
