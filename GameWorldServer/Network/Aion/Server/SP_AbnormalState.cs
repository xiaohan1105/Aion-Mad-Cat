using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbnormalState : ServerPacket
    {
        ICollection<SkillEffect> m_effects;
        AbnormalState m_abnormalStatus;

        public SP_AbnormalState(PlayerObject player)
        {
            m_effects = player.EffectController.AbnormalEffects;
            m_abnormalStatus = player.EffectController.AbnormalStatus;
        }
        public override void WritePacket()
        {
            WriteInt((int)m_abnormalStatus);
            WriteInt(0);
            WriteInt(0);
            WriteByte(127);

            WriteShort(m_effects.Count);

            foreach (var effect in m_effects)
            {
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
