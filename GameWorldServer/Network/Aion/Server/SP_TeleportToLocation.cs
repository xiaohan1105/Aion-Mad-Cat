using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using MathCore;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_TeleportToLocation : ServerPacket
    {
        TeleportAnimation _animation;
        uint _worldId, _instanceId;
        byte _heading;
        bool _instance;
        Vector3F _coordinate;

        public SP_TeleportToLocation(TeleportAnimation animation, uint worldId, uint instanceId, bool instance, Vector3F coordinate, byte heading)
        {
            _animation = animation;
            _worldId = worldId;
            _instanceId = instanceId;
            _instance = instance;
            _coordinate = coordinate;
            _heading = heading;
        }

        public override void WritePacket()
        {
            WriteByte((byte)_animation);
            WriteUInt(_worldId);
            WriteUInt(_instance ? _instanceId : _worldId);
            WritePosition(_coordinate);
            WriteByte(_heading);
        }
    }
}
