using Common.Network.Packets.Aion;
using GameWorldServer.Model.Rankings.Abyss;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbyssRankUpdate : ServerPacket
    {
        byte m_action;
        uint m_playerId;
        AbyssRank m_rank;
        public static SP_AbyssRankUpdate CreateRankUpdate(AbyssRank rank) => new SP_AbyssRankUpdate() { m_action = 0, m_playerId = rank.PlayerId, m_rank = rank };
        public override void WritePacket()
        {
            
            WriteByte(m_action);
            WriteUInt(m_playerId);
            switch (m_action)
            {
                case 0:
                    WriteInt((int)m_rank.Rank);
                    break;
                case 1://TODO Mentor
                    break;
                case 2://TODO Mentor
                    break;
                default:
                    break;
            }
        }
    }
}
