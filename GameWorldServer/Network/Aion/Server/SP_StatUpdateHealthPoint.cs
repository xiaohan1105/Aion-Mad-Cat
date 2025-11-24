using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_StatUpdateHealthPoint : ServerPacket
    {
        int _healthPoint, _maxHealthPoint;

        public SP_StatUpdateHealthPoint(int healthPoint, int maxHealthPoint)
        {
            _healthPoint = healthPoint;
            _maxHealthPoint = maxHealthPoint;
        }

        public override void WritePacket()
        {
            WriteInt(_healthPoint);
            WriteInt(_maxHealthPoint);
        }
    }
}
