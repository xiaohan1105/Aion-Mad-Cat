using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class AccessoryItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            var id = template.Id / 100000;
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.Accessories:
                    return (id >= (int)BrokerItemMask.AccessoryEar && id <= 1253) || (id == (int)BrokerItemMask.Plume || id == (int)BrokerItemMask.Bracelet);
                case BrokerItemMask.AccessoryHead:
                    return id >= 1250 && id <= 1253;
                default:
                    return (int)mask == id;
            }
        }
    }
}
