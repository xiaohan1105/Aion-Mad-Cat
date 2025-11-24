using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_RideRobot : ServerPacket
    {
        PlayerObject m_player;

        public SP_RideRobot(PlayerObject player)
        {
            m_player = player;
        }

        public override void WritePacket()
        {
            WriteUInt(m_player.ObjectId);
            WriteInt(m_player.PlayerController.RideRobotId);
        }
    }
}
