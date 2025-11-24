using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class FurnitureItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            var id = template.Id / 100000;
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.Furniture:
                    return id >= (int)BrokerItemMask.FurnitureInDoorWallMounted && id <= (int)BrokerItemMask.FurnitureInDoorOutDoor;
                case BrokerItemMask.FurnitureInDoor:
                    return id >= (int)BrokerItemMask.FurnitureInDoorWallMounted && id <= (int)BrokerItemMask.FurnitureInDoorRugs;
                default:
                    return (int)mask == id;
            }
        }
    }
}
