using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_StatUpdateManaPoint : ServerPacket
    {
        int _manaPoint, _maxManaPoint;

        public SP_StatUpdateManaPoint(int manaPoint, int maxManaPoint)
        {
            _manaPoint = manaPoint;
            _maxManaPoint = maxManaPoint;
        }

        public override void WritePacket()
        {
            WriteInt(_manaPoint);
            WriteInt(_maxManaPoint);
        }
    }
}
