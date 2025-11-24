using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.Broker.Factories
{
    public class BrokerFactory
    {
        public static BrokerItem CreateBrokerItem(PlayerObject player, ItemObject item, long count, long price, bool isPartSale)
        {
            return new BrokerItem(player, item, count, price, isPartSale);
        }
    }
}
