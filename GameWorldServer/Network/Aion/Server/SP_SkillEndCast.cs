using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SkillEndCast : ServerPacket
    {
        SkillObject m_skill;

        public SP_SkillEndCast(SkillObject skill)
        {
            m_skill = skill;
        }

        public override void WritePacket()
        {
            WriteUInt(m_skill.Effector.ObjectId);
            WriteByte(m_skill.TargetType);
            switch (m_skill.TargetType)
            {
                case 0:
                case 3:
                case 4:
                    WriteUInt(m_skill.FirstTargetObjectId);
                    break;
                case 1:
                    WritePosition(m_skill.TargetLocation);
                    break;
                case 2:
                    WritePosition(m_skill.TargetLocation);
                    WriteBytes(new byte[8 * 4]);
                    break;
            }
            WriteUShort((ushort)m_skill.Template.Id);
            WriteByte((byte)m_skill.SkillLevel);
            WriteInt(m_skill.DelayTime);
            WriteShort(m_skill.HitTime);
            WriteByte(0);

            WriteUShort((ushort)m_skill.SkillChildType);

            WriteByte((byte)m_skill.DashState);

            switch (m_skill.DashState)
            {
                case DashState.RandomMoveLocation:
                case DashState.Dash:
                case DashState.BackDash:
                case DashState.MoveBehind:
                case DashState.RobotMoveLocation:
                    WriteByte(m_skill.TargetHeading);
                    WritePosition(m_skill.TargetLocation);
                    break;
            }

            WriteShort(m_skill.SkinId);

            WriteShort(m_skill.TargetEffects.Count);
            foreach (var effect in m_skill.TargetEffects)
            {
                WriteUInt(effect.Effected?.ObjectId ?? 0);
                WriteByte((byte)effect.EffectResultStatus);// 0 - NORMAL, 1 - ABSORBED, 2 - CONFLICT
                WriteByte(effect.Effected?.CreatureStats.HealthPercent ?? 0);

                WriteByte(m_skill.Effector.CreatureStats.HealthPercent);

                WriteByte((byte)effect.SkillEffectStatus);
                WriteByte((byte)effect.EffectMoveType);//Move type
                WriteShort(0);

                WriteByte(effect.SignetLevel);// current carve signet count

                switch (effect.SkillEffectStatus)
                {
                    case SkillEffectStatus.Stumble:
                    case SkillEffectStatus.KnockBack:
                    case SkillEffectStatus.OpenArial:
                    case SkillEffectStatus.CloseArial:
                        WritePosition(effect.TargetLocation);
                        break;
                    case SkillEffectStatus.Spin:
                        WriteByte(effect.TargetHeading);
                        break;
                    default:
                        switch (effect.EffectMoveType)
                        {
                            case EffectMoveType.KnockBack:
                            case EffectMoveType.Pull:
                                WritePosition(effect.TargetLocation);
                                break;
                        }
                        break;
                }

                WriteByte((byte)m_skill.Template.RequiredLeftweapon);//Dual hand lefthandweapon

                WriteBool(false);//Mp Heal

                WriteInt(effect.Value);//Damage / heal etc.

                WriteByte((byte)effect.AttackStatus);//Attack status

                WriteByte((byte)effect.ShieldType);//Shield status

                if (m_skill.Template.RequiredLeftweapon == LeftWeaponType.Dual)
                {
                    WriteBool(true);
                    WriteInt(0);
                    WriteByte(10);
                    WriteByte(0);
                }

                switch (effect.ShieldType)
                {
                    case ShieldType.Reflector:
                    case ShieldType.HolyProtect:
                    case ShieldType.Protect:
                        WriteUInt(effect.ShieldEffector.ObjectId);
                        WriteInt(effect.ShieldDamage);
                        WriteInt(effect.ShieldSkillId);
                        WriteInt(effect.ReflectedDamage);
                        WriteInt(effect.ReflectedSkillId);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
