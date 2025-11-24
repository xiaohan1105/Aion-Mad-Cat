using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_LootItems : ClientPacket
    {
        uint m_lootedNpcObjetId;
        byte m_dropIndex;

        public override void ReadProcessPacket()
        {
            m_lootedNpcObjetId = ReadUInt();
            m_dropIndex = ReadByte();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            if(player != null && player.NearbyList.Contains(m_lootedNpcObjetId))
            {
                var npc = player.NearbyList[m_lootedNpcObjetId];
                if(npc is NpcObject)
                {
                    ((NpcObject)npc).NpcController.OnLootPlayer(player, m_dropIndex);
                }
            }
        }
    }
}
