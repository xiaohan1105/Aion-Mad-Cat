using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class AlwaysNoResistEffectTemplate : AEffectTemplate
    {
        int m_value;//9
        public AlwaysNoResistEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.AlwaysNoResist, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            int.TryParse(Reserveds[9], out m_value);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved1(Order, m_value);
            effect.SetReserved3(Order, AttackStatusObserver.CreateAttackerObserver(s =>
            {
                if (s.GetBaseStatus() == AttackStatus.Resist)
                {
                    effect.SetReserved1(Order, (int)effect.GetReserved1(Order) - 1);

                    if ((int)effect.GetReserved1(Order) == 0)
                        effect.EndEffect();

                    return false;
                }
                return true;
            }));
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.AddAttackCalculateObserver((AttackStatusObserver)effect.GetReserved3(Order));
        }

        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.RemoveAttackCalculateObserver((AttackStatusObserver)effect.GetReserved3(Order));
        }
    }
}
