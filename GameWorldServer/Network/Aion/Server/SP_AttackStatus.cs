using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AttackStatus : ServerPacket
    {
        ACreatureObject m_owner, m_attacker;
        StatAction m_action;
        EffectType m_effectAction;
        int m_value, m_skillId;

        public SP_AttackStatus(ACreatureObject owner, ACreatureObject attacker, int value, StatAction action = StatAction.Regular, int skillId = 0, EffectType effectAction = EffectType.CancelCasting)
        {
            m_owner = owner;
            m_attacker = attacker;
            m_action = action;
            m_value = value;
            m_skillId = skillId;
            m_effectAction = effectAction;
        }

        public override void WritePacket()
        {
            if (m_action == StatAction.Regular || m_action == StatAction.Damage || m_action == StatAction.DelayDamage)
            {
                WriteUInt(m_owner?.ObjectId ?? 0);
                WriteUInt(m_attacker?.ObjectId ?? 0);
            }
            else
            {
                WriteUInt(m_attacker?.ObjectId ?? 0);
                WriteUInt(0);
            }

            switch (m_action)
            {
                case StatAction.Attack:
                case StatAction.Damage:
                case StatAction.DelayDamage:
                    WriteInt(-m_value);
                    break;
                default:
                    WriteInt(m_value);
                    break;
            }
            WriteByte((byte)m_action);
            switch (m_action)
            {
                case StatAction.Mp:
                case StatAction.HealMp:
                case StatAction.NaturalMp:
                case StatAction.AbsordedMp:
                    WriteByte(m_owner?.CreatureStats.ManaPercent ?? 0);
                    break;
                default:
                    WriteByte(m_owner?.CreatureStats.HealthPercent ?? 0);
                    break;
            }
            WriteShort(m_skillId);
            WriteShort(m_attacker is PlayerObject ? SkillService.GetSkillSkinId(m_attacker as PlayerObject, m_skillId) : 0);
            if(m_skillId != 0)
                WriteShort((short)m_effectAction);
            else
                WriteShort((short)EffectType.CancelCasting);
        }
    }
}
