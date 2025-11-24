using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;
using System;

namespace GameWorldServer.Model.Broker.Filters
{
    public class ArmorItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            var id = template.Id / 100000;
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.Armors:
                    return id >= (int)BrokerItemMask.ArmorClothTorso && id <= (int)BrokerItemMask.ArmorShield;
                case BrokerItemMask.ArmorCloth:
                    return id >= (int)BrokerItemMask.ArmorClothTorso && id <= (int)BrokerItemMask.ArmorClothFoot;
                case BrokerItemMask.ArmorRobe:
                    return id >= (int)BrokerItemMask.ArmorRobeTorso && id <= (int)BrokerItemMask.ArmorRobeFoot;
                case BrokerItemMask.ArmorLeather:
                    return id >= (int)BrokerItemMask.ArmorLeatherTorso && id <= (int)BrokerItemMask.ArmorLeatherFoot;
                case BrokerItemMask.ArmorPlate:
                    return id >= (int)BrokerItemMask.ArmorPlateTorso && id <= (int)BrokerItemMask.ArmorPlateFoot;
                default:
                    return (int)mask == id;
            }
        }
    }
}
