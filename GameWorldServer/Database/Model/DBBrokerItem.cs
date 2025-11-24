using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("broker")]
    public class DBBrokerItem : DbData
    {
        uint m_sellerId;
        string m_sellerName;
        uint m_itemObjectId;
        string m_creatorName;
        long m_price;
        long m_count;
        long m_selledCount;
        DateTime m_expireTime;
        DateTime m_registedTime;
        DateTime m_settleTime;
        bool m_isSold;
        bool m_isSelled;
        bool m_isPartsale;
        bool m_isRegFreeLvl2;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("seller_id")]
        public uint SellerId { get => m_sellerId; set { m_sellerId = value; OnPropertyChanged(); } }
        [DbJoin(typeof(DBPlayer), "name")]
        public string SellerName { get => m_sellerName; set => m_sellerName = value; }
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBItem), "object_id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("item_object_id")]
        public uint ItemObjectId { get => m_itemObjectId; set { m_itemObjectId = value; OnPropertyChanged(); } }
        [DbJoin(typeof(DBItem), "creator_name")]
        public string CreatorName { get => m_creatorName; set => m_creatorName = value; }
        [DbColumn("price")]
        public long Price { get => m_price; set { m_price = value; OnPropertyChanged(); } }
        [DbColumn("count")]
        public long Count { get => m_count; set { m_count = value; OnPropertyChanged(); } }
        [DbColumn("selled_count")]
        public long SelledCount { get => m_selledCount; set { m_selledCount = value; OnPropertyChanged(); } }
        [DbColumn("expire_time")]
        public DateTime ExpireTime { get => m_expireTime; set { m_expireTime = value; OnPropertyChanged(); } }
        [DbColumn("registed_time")]
        public DateTime RegistedTime { get => m_registedTime; set { m_registedTime = value; OnPropertyChanged(); } }
        [DbColumn("settle_time")]
        public DateTime SettleTime { get => m_settleTime; set { m_settleTime = value; OnPropertyChanged(); } }
        [DbColumn("is_sold")]
        public bool IsSold { get => m_isSold; set { m_isSold = value; OnPropertyChanged(); } }
        [DbColumn("is_selled")]
        public bool IsSelled { get => m_isSelled; set { m_isSelled = value; OnPropertyChanged(); } }
        [DbColumn("is_partsale")]
        public bool IsPartsale { get => m_isPartsale; set { m_isPartsale = value; OnPropertyChanged(); } }
        [DbColumn("is_reg_free_lvl_2")]
        public bool IsRegFreeLvl2 { get => m_isRegFreeLvl2; set { m_isRegFreeLvl2 = value; OnPropertyChanged(); } }

        public DBBrokerItem() : base()
        {
        }

        public DBBrokerItem(uint sellerId, uint itemObjectId, long price, long count, bool isPartsale, DateTime expireTime) : base()
        {
            m_sellerId = sellerId;
            m_itemObjectId = itemObjectId;
            m_price = price;
            m_count = count;
            m_isPartsale = isPartsale;
            m_expireTime = expireTime;
        }
    }
}
