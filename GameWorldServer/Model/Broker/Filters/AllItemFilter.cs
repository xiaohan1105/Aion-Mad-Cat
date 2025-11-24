using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class AllItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template) => true;
    }
}
