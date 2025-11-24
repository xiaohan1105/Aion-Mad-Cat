using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class WeaponItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            var id = template.Id / 100000;
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.Weapons:
                    return id >= (int)BrokerItemMask.WeaponSword && id <= (int)BrokerItemMask.WeaponHarp;
                default:
                    return (int)mask == id;
            }
        }
    }
}
