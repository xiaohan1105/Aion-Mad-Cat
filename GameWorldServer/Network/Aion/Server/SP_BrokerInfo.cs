using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Broker;
using GameWorldServer.Model.Broker.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_BrokerInfo : ServerPacket
    {
        #region Variables
        BrokerPacketType m_type;
        BrokerPlayer m_brokerPlayer;
        BrokerItem m_item;
        IEnumerable<BrokerItem> m_items;
        byte m_count;
        BrokerMessage m_message;
        long m_totalKinah;
        uint m_itemObjId;
        long m_avgPrice, m_minPrice, m_maxPrice;
        bool m_showIcon;
        #endregion
        #region Create Methods
        public static SP_BrokerInfo CreateMessage(BrokerMessage message) => new SP_BrokerInfo(BrokerPacketType.RegisterItem, null, 0, message);
        public static SP_BrokerInfo CreateSearch(BrokerPlayer brokerPlayer) => new SP_BrokerInfo(BrokerPacketType.Search, brokerPlayer);
        public static SP_BrokerInfo CreateRegistedItem(BrokerItem brokerItem, byte itemsCount) => new SP_BrokerInfo(BrokerPacketType.RegisterItem, brokerItem, itemsCount);
        public static SP_BrokerInfo CreateRegistedItems(IEnumerable<BrokerItem> brokerItems) => new SP_BrokerInfo(BrokerPacketType.RegistedItems, brokerItems);
        public static SP_BrokerInfo CreateShowSelledIcon(long totalKinah) => new SP_BrokerInfo(BrokerPacketType.SelledItems, totalKinah, true);
        public static SP_BrokerInfo CreateUnshowSelledIcon() => new SP_BrokerInfo(BrokerPacketType.RemoveSelledItem);
        public static SP_BrokerInfo CreateShowSelledItems(IEnumerable<BrokerItem> brokerItems, long totalKinah, bool showIcon = false) => new SP_BrokerInfo(BrokerPacketType.SelledItems, brokerItems, totalKinah, showIcon);
        public static SP_BrokerInfo CreateAddItemDialog(uint itemObjId, long avgPrice, long minPrice, long maxPrice) => new SP_BrokerInfo(BrokerPacketType.AddItemDialog, itemObjId, avgPrice, minPrice, maxPrice);
        public static SP_BrokerInfo CreateRemoveSelledItem() => new SP_BrokerInfo(BrokerPacketType.RemoveSelledItem);
        #endregion
        SP_BrokerInfo(BrokerPacketType type)
        {
            m_type = type;
        }
        SP_BrokerInfo(BrokerPacketType type, long totalKinah, bool showIcon) : this(type)
        {
            m_totalKinah = totalKinah;
            m_showIcon = showIcon;
            m_items = new List<BrokerItem>();
        }
        SP_BrokerInfo(BrokerPacketType type, BrokerPlayer brokerPlayer) : this(type)
        {
            m_brokerPlayer = brokerPlayer;
        }
        SP_BrokerInfo(BrokerPacketType type, IEnumerable<BrokerItem> brokerItems) : this(type)
        {
            m_items = brokerItems;
        }
        SP_BrokerInfo(BrokerPacketType type, IEnumerable<BrokerItem> brokerItems, long totalKinah, bool showIcon) : this(type)
        {
            m_items = brokerItems;
            m_totalKinah = totalKinah;
            m_showIcon = showIcon;
        }
        SP_BrokerInfo(BrokerPacketType type, BrokerItem brokerItem = null, byte count = 0, BrokerMessage message = BrokerMessage.None) : this(type)
        {
            m_item = brokerItem;
            m_count = count;
            m_message = message;
        }

        SP_BrokerInfo(BrokerPacketType type, uint itemObjId, long avgPrice, long minPrice, long maxPrice) : this(type)
        {
            m_itemObjId = itemObjId;
            m_avgPrice = avgPrice;
            m_minPrice = minPrice;
            m_maxPrice = maxPrice;
        }

        public override void WritePacket()
        {
            WriteByte((byte)m_type);
            switch (m_type)
            {
                case BrokerPacketType.Search:
                    Search();
                    break;
                case BrokerPacketType.RegistedItems:
                    RegistedItems();
                    break;
                case BrokerPacketType.RegisterItem:
                    RegisterItem();
                    break;
                case BrokerPacketType.SelledItems:
                    SelledItems();
                    break;
                case BrokerPacketType.RemoveSelledItem:
                    WriteByte(0);
                    break;
                case BrokerPacketType.AddItemDialog:
                    AddItemDialog();
                    break;
                default:
                    break;
            }
        }
        void Search()
        {
            WriteInt(m_brokerPlayer.Count);//All count
            WriteBool(false);
            WriteShort(m_brokerPlayer.Page);//Page
            WriteShort(m_brokerPlayer.Items.Count);//View count
            foreach (var item in m_brokerPlayer.Items)
            {
                WriteItem(item);
            }
        }

        void RegisterItem()
        {
            WriteByte((byte)m_message);
            switch (m_message)
            {
                case BrokerMessage.None:
                    WriteByte(m_count);
                    WriteRegistedItemInfo(m_item);
                    break;
                default:
                    Skip(107);
                    break;
            }
        }

        void RegistedItems()
        {
            WriteInt(0);
            WriteShort(m_items.Count());
            foreach (var item in m_items)
            {
                WriteRegistedItemInfo(item);
            }
        }

        void SelledItems()
        {
            WriteLong(m_totalKinah);
            WriteShort(m_items.Count());
            WriteInt(0);
            WriteBool(m_showIcon);
            WriteShort(m_items.Count());
            foreach (var item in m_items)
            {
                WriteInt(item.SourceItem.TemplateId);
                WriteLong(item.TotalSelledPrice);
                WriteLong(item.SelledCount);
                WriteLong(item.SelledCount);
                WriteInt(item.SelledTime.ToUnixSec() / 60);
                ItemPacket.CreateSinglePacket(null, item.SourceItem, ItemBlobType.ManaStoneInfo).WriteBlob(this);
                WriteString(item.CreatorName);
                WriteLong(item.TaxPrice * item.SelledCount);
            }
        }

        void AddItemDialog()
        {
            WriteBool(false);
            WriteUInt(m_itemObjId);
            WriteLong(m_avgPrice);
            WriteByte((byte)(m_minPrice == m_maxPrice ? 2 : 0));
            WriteLong(m_minPrice);
            WriteLong(m_maxPrice);
        }

        void WriteRegistedItemInfo(BrokerItem item)
        {
            WriteUInt(item.SourceItem.ObjectId);
            WriteInt(item.SourceItem.TemplateId);

            WriteLong(item.TotalPrice);//Price 

            WriteLong(item.Count);
            WriteLong(item.Count);//Unk delta

            WriteByte((byte)(item.ExpireTime - DateTime.Now).TotalDays);//Day left

            ItemPacket.CreateSinglePacket(null, item.SourceItem, ItemBlobType.ManaStoneInfo).WriteBlob(this);

            WriteString(item.CreatorName);//Creator
            ItemPacket.CreateSinglePacket(null, item.SourceItem, ItemBlobType.IdentificationInfo).WriteBlob(this);
            ItemPacket.CreateSinglePacket(null, item.SourceItem, ItemBlobType.PolishInfo).WriteBlob(this);
            WriteBool(false);
            WriteBool(item.IsPartsale);
            WriteLong(item.TaxPrice);
        }

        void WriteItem(BrokerItem item)
        {
            WriteUInt(item.SourceItem.ObjectId);
            WriteInt(item.SourceItem.TemplateId);
            
            WriteLong(item.TotalPrice);

            WriteLong(item.Count);
            WriteLong(item.Count);

            ItemPacket.CreateSinglePacket(null, item.SourceItem, ItemBlobType.ManaStoneInfo).WriteBlob(this);
            WriteString(item.SellerName);//Seller
            WriteString(item.CreatorName);//Creator
            ItemPacket.CreateSinglePacket(null, item.SourceItem, ItemBlobType.IdentificationInfo).WriteBlob(this);
            ItemPacket.CreateSinglePacket(null, item.SourceItem, ItemBlobType.PolishInfo).WriteBlob(this);
            WriteBool(false);
            WriteBool(item.IsPartsale);
        }
    }
    enum BrokerPacketType
    {
        Search = 0,
        RegistedItems = 1,
        RegisterItem = 3,
        SelledItems = 5,
        RemoveSelledItem = 6,
        AddItemDialog = 7
    }
}
