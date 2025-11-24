using Common.Network.Packets.Aion;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SearchNpc : ClientPacket
    {
        int m_npcId;

        public override void ReadProcessPacket()
        {
            m_npcId = ReadInt();
        }

        public override void RunProcessPacket()
        {
            ((AionClientConnection)Connection).Player.PlayerController.ShowNpcOnMap(m_npcId);
        }
    }
}
