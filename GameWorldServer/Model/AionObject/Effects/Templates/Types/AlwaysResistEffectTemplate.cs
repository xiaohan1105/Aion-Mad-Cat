using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class AlwaysResistEffectTemplate : AEffectTemplate
    {
        int m_value;//9
        public AlwaysResistEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.AlwaysResist, skillTemplate)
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
            effect.SetReserved3(Order, AttackStatusObserver.CreateAttackObserver(s =>
            {
                if (s.GetBaseStatus() == AttackStatus.Resist)
                {
                    effect.SetReserved1(Order, (int)effect.GetReserved1(Order) - 1);

                    if ((int)effect.GetReserved1(Order) == 0)
                        effect.EndEffect();

                    return true;
                }
                return false;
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
