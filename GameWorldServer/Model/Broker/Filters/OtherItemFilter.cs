using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Broker.Filters
{
    public class OtherItemFilter : ABrokerItemFilter
    {
        #region Variables
        ABrokerItemFilter[] m_filters;
        #endregion
        public OtherItemFilter()
        {
            IEnumerable<BrokerItemMask> masks = Enum.GetValues(typeof(BrokerItemMask)).Cast<BrokerItemMask>().Where(m => m.IsMainGroup());
            m_filters = new ABrokerItemFilter[masks.Count() - 2];
            int index = 0;
            foreach (var mask in masks)
            {
                if (mask != BrokerItemMask.All && mask != BrokerItemMask.Other)
                {
                    m_filters[index++] = (ABrokerItemFilter)Activator.CreateInstance(mask.GetFilterType());
                }
            }
        }

        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            return Array.TrueForAll(m_filters, f => !f.IsMatches(mask, template));
        }
    }
}
