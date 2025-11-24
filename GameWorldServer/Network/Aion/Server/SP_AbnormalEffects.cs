using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbnormalEffects : ServerPacket
    {
        ICollection<SkillEffect> m_effects;
        AbnormalState m_abnormalStatus;
        ACreatureObject m_effected;

        public SP_AbnormalEffects(ACreatureObject effected)
        {
            m_effected = effected;
            m_effects = effected.EffectController.AbnormalEffects;
            m_abnormalStatus = effected.EffectController.AbnormalStatus;
        }
        public override void WritePacket()
        {
            byte effectType;
            WriteUInt(m_effected.ObjectId);
            WriteByte(effectType = (byte)(m_effected is PlayerObject ? 2 : 1));
            WriteInt(0);//Time?
            WriteInt((int)m_abnormalStatus);
            WriteInt(0);
            WriteByte(127);

            WriteShort(m_effects.Count);

            foreach (var effect in m_effects)
            {
                if(effectType == 2)
                    WriteUInt(effect.Effector.ObjectId);
                WriteUShort(effect.SkillId);
                WriteByte((byte)effect.SkillLevel);
                WriteByte((byte)effect.SkillTemplate.TargetSlot);
                WriteInt(effect.RemainTime);
                WriteShort(0);
            }
        }
    }
}
