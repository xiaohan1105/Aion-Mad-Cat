using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SummonPanel : ServerPacket
    {
        #region Variables
        protected SummonObject m_summon;
        #endregion
        public SP_SummonPanel(SummonObject summon)
        {
            m_summon = summon;
        }
        public override void WritePacket()
        {
            WriteUInt(m_summon.ObjectId);
            WriteShort(m_summon.Level);
            WriteLong(0);
            WriteInt(m_summon.CreatureStats.HealthPoint);
            WriteInt(m_summon.CreatureStats.MaxHealthPoint.Value);
            WriteInt(m_summon.CreatureStats.PhysicalAttack.Value);
            WriteShort(m_summon.CreatureStats.PhysicalDefend.Value);
            WriteShort(0);
            WriteShort(m_summon.CreatureStats.MagicalResist.Value);
            WriteShort(0);
            WriteShort(0);
            WriteInt(m_summon.LifeTime);
        }
    }
}
