using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ConvertHealEffectTemplate : AEffectTemplate
    {
        private ushort m_delta;//reserved1
        private ushort m_hitValue;//reserved2
        private bool m_percent;//reserved6
        private ushort m_totalDelta;//reserved7
        private int m_totalHitValue;//reserved8
        private bool m_hitPercent;//reserved9
        private HealType m_healType;//reserved13
        private HitType m_hitType;//reserved_cond1
        public ConvertHealEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.ConvertHeal, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_hitValue);
            if (Reserveds[6] == "1") m_percent = true;
            ushort.TryParse(Reserveds[7], out m_totalDelta);
            int.TryParse(Reserveds[8], out m_totalHitValue);
            if (Reserveds[9] == "1") m_hitPercent = true;
            Enum.TryParse(Reserveds[13], true, out m_healType);

            Enum.TryParse(ReservedCond1, true, out m_hitType);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved3(Order, AttackShieldObserver.CreateConvertHealShield(effect, EffectType, m_healType, m_hitType, m_hitValue + m_delta * effect.SkillLevel, m_totalHitValue + m_totalDelta * effect.SkillLevel, ReservedCond1Prob2, ReservedCond1Prob1, m_hitPercent, m_percent));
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
