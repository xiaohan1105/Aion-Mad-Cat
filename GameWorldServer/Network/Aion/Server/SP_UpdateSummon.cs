using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_UpdateSummon : ServerPacket
    {
        #region Variables
        protected SummonObject m_summon;
        #endregion
        public SP_UpdateSummon(SummonObject summon)
        {
            m_summon = summon;
        }

        public override void WritePacket()
        {
            WriteByte(m_summon.Level);
            WriteShort((short)m_summon.Mode);
            WriteLong(0);
            WriteInt(m_summon.CreatureStats.HealthPoint);

            WriteInt(m_summon.CreatureStats.MaxHealthPoint.Value);
            WriteInt(m_summon.CreatureStats.PhysicalAttack.Value);
            WriteInt(m_summon.CreatureStats.PhysicalDefend.Value);
            WriteShort(m_summon.CreatureStats.MagicalResist.Value);
            WriteInt(m_summon.CreatureStats.MagicalDefend.Value);
            WriteShort(m_summon.CreatureStats.PhysicalAccuracy.Value);
            WriteShort(m_summon.CreatureStats.PhysicalCritical.Value);
            WriteShort(m_summon.CreatureStats.MagicalSkillBoost.Value);
            WriteShort(m_summon.CreatureStats.MagicalSkillBoostResist.Value);
            WriteShort(m_summon.CreatureStats.MagicalAccuracy.Value);
            WriteShort(m_summon.CreatureStats.MagicalCritical.Value);
            WriteShort(m_summon.CreatureStats.Parry.Value);
            WriteShort(m_summon.CreatureStats.Dodge.Value);

            WriteInt(m_summon.CreatureStats.MaxHealthPoint.Base);
            WriteInt(m_summon.CreatureStats.PhysicalAttack.Base);
            WriteInt(m_summon.CreatureStats.PhysicalDefend.Base);
            WriteShort(m_summon.CreatureStats.MagicalResist.Base);
            WriteInt(m_summon.CreatureStats.MagicalDefend.Base);
            WriteShort(m_summon.CreatureStats.PhysicalAccuracy.Base);
            WriteShort(m_summon.CreatureStats.PhysicalCritical.Base);
            WriteShort(m_summon.CreatureStats.MagicalSkillBoost.Base);
            WriteShort(m_summon.CreatureStats.MagicalSkillBoostResist.Base);
            WriteShort(m_summon.CreatureStats.MagicalAccuracy.Base);
            WriteShort(m_summon.CreatureStats.MagicalCritical.Base);
            WriteShort(m_summon.CreatureStats.Parry.Base);
            WriteShort(m_summon.CreatureStats.Dodge.Base);
        }
    }
}
