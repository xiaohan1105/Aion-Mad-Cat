using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class WingItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.Wings:
                    return template.Id / 100000 == (int)BrokerItemMask.Wings;
                default:
                    return false;
            }
        }
    }
}
