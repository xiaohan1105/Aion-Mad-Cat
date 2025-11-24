using Common.Network.Packets.Aion;
using GameWorldServer.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Attack : ServerPacket
    {
        byte m_attackNo;
        short m_time;
        AttackType _type;
        AttackResult[] m_attackResults;
        ACreatureObject m_attacker, m_target;

        public SP_Attack(ACreatureObject attacker, ACreatureObject target, byte attackNo, short time, AttackType type, params AttackResult[] attackResults)
        {
            m_attacker = attacker;
            m_target = target;
            m_attackNo = attackNo;
            m_time = time;
            _type = type;
            m_attackResults = attackResults;
        }

        public override void WritePacket()
        {
            WriteUInt(m_attacker.ObjectId);
            WriteByte(m_attackNo);
            WriteShort(m_time);
            WriteBool(m_attacker.IsFlying);// 0 = Ground Attacks | 1 = Air Attacks
            WriteByte((byte)(_type.HasFlag(AttackType.Physical) ? 0 : 1));//0, 1, 2
            WriteUInt(m_target.ObjectId);

            WriteByte(m_target.CreatureStats.HealthPercent);
            WriteByte(m_attacker.CreatureStats.HealthPercent);
            /**
             * 
             **/
            WriteInt(m_attackResults[0].AttackStatus.GetMask());// Attack status Crit, Parry, Dodge, Block

            WriteByte((byte)m_attackResults.Length);

            foreach (var attack in m_attackResults)
            {
                WriteInt(attack.Damage);
                WriteByte((byte)attack.AttackStatus);
                WriteByte((byte)attack.ShieldType);//shield Type: 1: reflector 2: normal shield 8: protect effect... TODO
                switch (attack.ShieldType)
                {
                    case ShieldType.Reflector:
                    case ShieldType.HolyProtect:
                    case ShieldType.Protect:
                        WriteUInt(attack.ShieldEffector.ObjectId);
                        WriteInt(attack.ShieldDamage);
                        WriteInt(attack.ShieldSkillId);
                        WriteInt(attack.ReflectedDamage);
                        WriteInt(attack.ReflectedSkillId);
                        break;
                    default:
                        break;
                }
            }
            WriteByte(0);//List size?
        }
    }
}
