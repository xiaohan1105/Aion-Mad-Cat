using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.World.Services;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.Trade
{
    public class TradeItem
    {
        #region Variables
        protected ItemTemplate m_template;
        protected long m_count;
        #endregion
        #region Properties
        public int ItemId => m_template.Id;
        public long Count => m_count;
        public ItemTemplate Template => m_template;
        #endregion
        public TradeItem(ItemTemplate itemTemplate, long count)
        {
            m_template = itemTemplate;
            m_count = count;
        }
    }
    public class TradeList
    {
        #region Variables
        protected List<TradeItem> m_tradeItems;
        protected long m_requiredKinah;
        protected int m_requiredAp;
        protected List<TradeItem> m_extraCurrencyItems;
        #endregion
        #region Properties
        public IEnumerable<TradeItem> TradeItems => m_tradeItems;
        public IEnumerable<TradeItem> ExtraCurrencyItems => m_extraCurrencyItems;
        public long RequiredKinah => m_requiredKinah;
        public long RequiredAp => m_requiredAp;
        #endregion
        public TradeList()
        {
            m_tradeItems = new List<TradeItem>();
            m_requiredKinah = 0;
            m_requiredAp = 0;
        }
        public void AddTradeItem(int itemId, long count)
        {
            if (DataManager.Instance.ItemTemplates.Contains(itemId))
            {
                m_tradeItems.Add(new TradeItem(DataManager.Instance.ItemTemplates[itemId], count));
            }
        }
        public void CalculateRequiredKinah(Race race, int modifier)
        {
            m_requiredKinah = 0;
            foreach (var item in m_tradeItems)
            {
                m_requiredKinah += PricesService.Instance.GetPrice(race, item.Template.Price * item.Count * (modifier / 100f));
            }
        }

        public void CalculateExtraCurrencyItems()
        {
            m_extraCurrencyItems = new List<TradeItem>();
            foreach (var item in m_tradeItems)
            {
                if(item.Template.ExtraCurrencyItem != null)
                {
                    if (DataManager.Instance.ItemTemplates.Contains(item.Template.ExtraCurrencyItem))
                    {
                        m_extraCurrencyItems.Add(new TradeItem(DataManager.Instance.ItemTemplates[item.Template.ExtraCurrencyItem], item.Template.ExtraCurrencyItemCount));
                    }
                }
            }
        }
    }

}
