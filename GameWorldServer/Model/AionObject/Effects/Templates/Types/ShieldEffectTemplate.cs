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
    class ShieldEffectTemplate : AEffectTemplate
    {
        private ushort m_hitDelta;//reserved1
        private ushort m_hitValue;//reserved2
        private byte m_radius;//reserved5
        private bool m_percent;//reserved6
        private ushort m_hitTotalValue;//reserved8
        private HitType m_hitType;//reserved_cond1
        public ShieldEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Shield, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_hitDelta);
            ushort.TryParse(Reserveds[2], out m_hitValue);
            byte.TryParse(Reserveds[5], out m_radius);
            if (Reserveds[6] == "1") m_percent = true;
            ushort.TryParse(Reserveds[8], out m_hitTotalValue);

            Enum.TryParse(ReservedCond1, true, out m_hitType);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved3(Order, AttackShieldObserver.CreateShield(effect, EffectType, m_hitType, m_hitValue, m_hitDelta, m_hitTotalValue, m_radius, m_percent, ReservedCond1Prob2, ReservedCond1Prob1));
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
