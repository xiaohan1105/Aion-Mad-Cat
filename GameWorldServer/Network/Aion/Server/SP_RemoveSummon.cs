using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_RemoveSummon : ServerPacket
    {
        #region Variables
        protected SummonObject m_summon;
        #endregion
        public SP_RemoveSummon(SummonObject summon)
        {
            m_summon = summon;
        }

        public override void WritePacket()
        {
            WriteUInt(m_summon.ObjectId);
        }
    }
}
