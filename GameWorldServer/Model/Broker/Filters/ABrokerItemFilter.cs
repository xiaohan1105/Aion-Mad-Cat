using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public abstract class ABrokerItemFilter
    {
        public abstract bool IsMatches(BrokerItemMask mask, ItemTemplate template);
    }
}
