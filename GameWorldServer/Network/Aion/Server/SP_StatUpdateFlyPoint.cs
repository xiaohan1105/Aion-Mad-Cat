using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    class SP_StatUpdateFlyPoint : ServerPacket
    {
        int _flyPoint, _maxFlyPoint;

        public SP_StatUpdateFlyPoint(int flyPoint, int maxFlyPoint)
        {
            _flyPoint = flyPoint;
            _maxFlyPoint = maxFlyPoint;
        }

        public override void WritePacket()
        {
            WriteInt(_flyPoint);
            WriteInt(_maxFlyPoint);
        }
    }
}
