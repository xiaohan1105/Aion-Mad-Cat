using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_AbyssPlayerRanks : ClientPacket
    {
        Race m_race;
        public override void ReadProcessPacket()
        {
            m_race = (Race)ReadByte();
        }
        public override void RunProcessPacket()
        {
            var packets = AbyssPlayerService.Instance.GetRankingPackets(m_race);
            foreach (var packet in packets)
            {
                Connection.SendPacket(packet);
            }
        }
    }
}
