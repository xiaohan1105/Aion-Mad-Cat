using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class OneTimeBoostSkillAttackEffectTemplate : AEffectTemplate
    {//TODO Others
        float m_value;//2
        AttackHitType m_type;//5
        int m_count;//7
        public OneTimeBoostSkillAttackEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.OneTimeBoostSkillAttack, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            float.TryParse(Reserveds[2], out m_value);
            m_value = 1f + m_value / 100f;
            if (Enum.TryParse(Reserveds[5], true, out m_type)) m_type = AttackHitType.All;
            int.TryParse(Reserveds[7], out m_count);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved1(Order, m_count);

            Func<float> damageMultiplierFunc = () =>
            {
                effect.SetReserved1(Order, (int)effect.GetReserved1(Order) - 1);

                if ((int)effect.GetReserved1(Order) == 0)
                    effect.EndEffect();

                return m_value;
            };

            AttackMultiplyCalculateObserver multiplier = null;

            switch (m_type)
            {
                case AttackHitType.All:
                    multiplier = AttackMultiplyCalculateObserver.CreateDamageMultiplyObserver(damageMultiplierFunc);
                    break;
                case AttackHitType.Magical:
                    multiplier = AttackMultiplyCalculateObserver.CreateMagicalDamageMultiplyObserver(damageMultiplierFunc);
                    break;
                case AttackHitType.Physical:
                    multiplier = AttackMultiplyCalculateObserver.CreatePhysicalDamageMultiplyObserver(damageMultiplierFunc);
                    break;
                default:
                    break;
            }

            effect.SetReserved3(Order, multiplier);
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.AddAttackCalculateObserver((AttackMultiplyCalculateObserver)effect.GetReserved3(Order));
        }

        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.RemoveAttackCalculateObserver((AttackMultiplyCalculateObserver)effect.GetReserved3(Order));
        }
    }
}
