using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SelectAirline : ClientPacket
    {
        uint m_targetObjectId;
        int m_airlineId;
        short unk;
        public override void ReadProcessPacket()
        {
            m_targetObjectId = ReadUInt();
            m_airlineId = ReadInt();
            unk = ReadShort();
        }

        public override void RunProcessPacket()
        {
            Log.Hack($"Target: {m_targetObjectId} Id: {m_airlineId} Unk: {unk}");

            var player = ((AionClientConnection)Connection).Player;

            if (player.CreatureStats.AlreadyDespawn) return;

            if (!player.NearbyList.Contains(m_targetObjectId)) return;

            var target = player.NearbyList[m_targetObjectId];

            if (target is NpcObject)
            {
                var npcTarget = (NpcObject)target;
                TeleportService.TeleportToAirline(player, npcTarget, m_airlineId);
            }
        }
    }
}
