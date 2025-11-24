using Common.Network.Packets.Aion;
using Common.Utilities;
using MathCore;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_FlyMoveOnAirline : ClientPacket
    {
        uint m_worldId;
        Vector3F m_position;
        byte m_flightPathGroupId;
        int m_distance;

        public override void ReadProcessPacket()
        {
            m_worldId = ReadUInt();
            m_position = ReadCoordinates();
            m_flightPathGroupId = ReadByte();
            m_distance = ReadInt();
        }

        public override void RunProcessPacket()
        {
            Log.Hack($"m_worldId: {m_worldId} m_position: {m_position} m_flightPathGroupId: {m_flightPathGroupId} m_distance: {m_distance}");
            ((AionClientConnection)Connection).Player.PlayerMoveController.OnFlyMoveAirline(m_position, m_flightPathGroupId, m_distance);
        }
    }
}
