using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ItemUseDelay : ServerPacket
    {
        IEnumerable<ItemUseDelay> m_itemUseDelays;

        public SP_ItemUseDelay(IEnumerable<ItemUseDelay> itemUseDelays)
        {
            m_itemUseDelays = itemUseDelays;
        }

        public override void WritePacket()
        {
            WriteShort(m_itemUseDelays.Count());
            TimeSpan left;
            foreach (var useDelay in m_itemUseDelays)
            {
                WriteShort(useDelay.DelayId);
                left = useDelay.Cooltime - DateTime.Now;
                WriteInt(left.Seconds > 0 ? left.Seconds : 0);
                WriteInt(useDelay.DelayTime);
            }
        }
    }
}
