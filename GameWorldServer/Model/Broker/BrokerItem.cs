using Common.Database;
using GameWorldServer.Config.Model;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System;

namespace GameWorldServer.Model.Broker
{
    public class BrokerItem
    {
        #region Variables
        protected DBBrokerItem m_dBBrokerItem;
        protected ItemObject m_sourceItem;
        #endregion
        #region Properties
        public DBBrokerItem DBBrokerItem => m_dBBrokerItem;
        public ItemObject SourceItem => m_sourceItem;
        public uint SellerId => m_dBBrokerItem.SellerId;
        public long Price => m_dBBrokerItem.Price;
        public long TotalPrice => Price * Count;
        public long TotalSelledPrice => Price * SelledCount;
        public long TotalSelledLessPrice => SelledCount * (Price - TaxPrice);
        public long TotalLessPrice => Count * (Price - TaxPrice);
        public long Count { get => m_dBBrokerItem.Count; set { m_dBBrokerItem.Count = value; m_sourceItem.Count = value; } }
        public long SelledCount { get => m_dBBrokerItem.SelledCount; set => m_dBBrokerItem.SelledCount = value; }
        public long TaxPrice => (long)Math.Round(Price * (m_dBBrokerItem.IsRegFreeLvl2 ? .02f : .04f));
        public DateTime ExpireTime => m_dBBrokerItem.ExpireTime;
        public bool IsPartsale => m_dBBrokerItem.IsPartsale;
        public bool IsRegFreeLvl2 => m_dBBrokerItem.IsRegFreeLvl2;
        public bool IsSelled { get => m_dBBrokerItem.IsSelled; set => m_dBBrokerItem.IsSelled = value; }
        public bool IsSold { get => m_dBBrokerItem.IsSold; set => m_dBBrokerItem.IsSold = value; }
        public string SellerName => m_dBBrokerItem.SellerName;
        public string CreatorName => m_dBBrokerItem.CreatorName == null ? "" : m_dBBrokerItem.CreatorName;
        public DateTime SelledTime { get => m_dBBrokerItem.SettleTime; set => m_dBBrokerItem.SettleTime = value; }
        public DateTime RegistedTime { get => m_dBBrokerItem.RegistedTime; set => m_dBBrokerItem.RegistedTime = value; }
        #endregion
        public BrokerItem(DBBrokerItem dBBrokerItem, DBItem item)
        {
            m_dBBrokerItem = dBBrokerItem;
            m_sourceItem = new ItemObject(item);
        }
        public BrokerItem(PlayerObject player, ItemObject item, long count, long price, bool isPartSale)
        {
            m_dBBrokerItem = new DBBrokerItem(player.ObjectId, item.ObjectId, price, count, isPartSale, DateTime.Now.AddDays(BrokerConfig.Instance.ExpireDays));
            m_dBBrokerItem.SellerName = player.Name;
            m_sourceItem = item;
            m_dBBrokerItem.CreatorName = item.CreatorName;
        }

    }
}
