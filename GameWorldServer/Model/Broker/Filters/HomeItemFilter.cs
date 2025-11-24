using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class HomeItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            var id = template.Id / 100000;
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.HomeDecor:
                    return id >= (int)BrokerItemMask.HomeDecorInDoor && id <= (int)BrokerItemMask.HomeDecorOurDoor;
                default:
                    return (int)mask == id;
            }
        }
    }
}
