using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class StunEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        byte m_unk11;//11
        byte m_unk12;//12
        byte m_unk16;//16
        public StunEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Stun, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArStun, m_elemental);
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.CreatureController.CancelCast();
            effect.Effected.MoveController.StopMove();

            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Stun);
            effect.AbnormalState |= AbnormalState.Stun;

            effect.Effected.SendPacketNearbyObjects(new SP_CreatureImmobilize(effect.Effected));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Stun);
        }
    }
}
