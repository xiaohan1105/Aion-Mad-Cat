using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ReflectorEffectTemplate : AEffectTemplate
    {
        private ushort m_delta;//reserved1
        private ushort m_hitValue;//reserved2
        private byte m_radiusMin;//reserved4
        private byte m_radiusMax;//reserved5
        private ushort m_totalDelta;//reserved7
        private int m_totalHitValue;//reserved8
        private HitType m_hitType;//reserved_cond1
        public ReflectorEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Reflector, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_hitValue);
            byte.TryParse(Reserveds[4], out m_radiusMin);
            byte.TryParse(Reserveds[5], out m_radiusMax);
            ushort.TryParse(Reserveds[7], out m_totalDelta);
            int.TryParse(Reserveds[8], out m_totalHitValue);

            Enum.TryParse(ReservedCond1, true, out m_hitType);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved3(Order, AttackShieldObserver.CreateReflectorShield(effect, EffectType, m_hitType, m_hitValue + m_delta * effect.SkillLevel, m_totalHitValue + m_totalDelta * effect.SkillLevel, m_radiusMax, m_radiusMin, ReservedCond1Prob2, ReservedCond1Prob1));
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
