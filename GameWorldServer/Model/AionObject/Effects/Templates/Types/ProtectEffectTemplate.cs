using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ProtectEffectTemplate : AEffectTemplate
    {
        private ushort m_unk1;//reserved1
        private ushort m_hitValue;//reserved2
        private byte m_radius;//reserved5
        private bool m_percent;//reserved6
        private ushort m_unk8;//reserved8
        private ushort m_hitTotalValue;//reserved9
        private HitType m_hitType;//reserved_cond1
        public ProtectEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Protect, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_unk1);
            ushort.TryParse(Reserveds[2], out m_hitValue);
            byte.TryParse(Reserveds[5], out m_radius);
            if (Reserveds[6] == "1") m_percent = true;
            ushort.TryParse(Reserveds[8], out m_unk8);
            ushort.TryParse(Reserveds[9], out m_hitTotalValue);

            Enum.TryParse(ReservedCond1, true, out m_hitType);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved3(Order, AttackShieldObserver.CreateProtectShield(effect, EffectType, m_hitType, m_hitValue, m_hitTotalValue, m_radius, m_percent, ReservedCond1Prob2, ReservedCond1Prob1));
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.AddAttackCalculateObserver((AttackShieldObserver)effect.GetReserved3(Order));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.RemoveAttackCalculateObserver((AttackShieldObserver)effect.GetReserved3(Order));
        }
    }
}
