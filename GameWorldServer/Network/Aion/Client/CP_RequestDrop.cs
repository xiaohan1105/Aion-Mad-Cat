using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_RequestDrop : ClientPacket
    {
        uint m_npcObjectId;
        bool m_close;

        public override void ReadProcessPacket()
        {
            m_npcObjectId = ReadUInt();
            m_close = ReadBool();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            if (player != null && player.NearbyList.Contains(m_npcObjectId))
            {
                var npc = player.NearbyList[m_npcObjectId];
                if (npc is NpcObject)
                {
                    if (m_close)
                    {
                        ((NpcObject)npc).NpcController.OnDropClose(player);
                    }
                    else
                    {
                        ((NpcObject)npc).NpcController.OnDropRequest(player);
                    }
                }
            }
        }
    }
}
