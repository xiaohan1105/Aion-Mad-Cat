using GameWorldServer.Model.Broker.Enums;
using System.Collections.Generic;

namespace GameWorldServer.Model.Broker
{
    public class BrokerPlayer
    {
        #region Variables
        List<BrokerItem> m_items;
        BrokerItemMask m_mask;
        BrokerSortType m_sortType;
        short m_page;
        int m_count;
        List<int> m_searchItems;
        #endregion
        #region Properties
        public List<BrokerItem> Items { get => m_items; set => m_items = value; }
        public BrokerItemMask Mask { get => m_mask; set => m_mask = value; }
        public BrokerSortType SortType { get => m_sortType; set => m_sortType = value; }
        public short Page { get => m_page; set => m_page = value; }
        public int Count { get => m_count; set => m_count = value; }
        public List<int> SearchItems { get => m_searchItems; set => m_searchItems = value; }
        #endregion
        public BrokerPlayer()
        {

        }
        public void Sort()
        {
            m_items.Sort((i1, i2) =>
             {
                 switch (m_sortType)
                 {
                     case BrokerSortType.Level:
                         return i1.SourceItem.Template.Level.CompareTo(i2.SourceItem.Template.Level);
                     case BrokerSortType.TotalPrice:
                         return (i1.Price * i1.Count).CompareTo(i2.Price * i2.Count);
                     case BrokerSortType.Price:
                         return i1.Price.CompareTo(i2.Price);
                     case BrokerSortType.Name:
                         return i1.SourceItem.Name.CompareTo(i2.SourceItem.Name);
                     default:
                         return i2.ExpireTime.CompareTo(i1.ExpireTime);
                 }
             });
        }
    }
}
