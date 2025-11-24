using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class AlwaysHitEffectTemplate : AEffectTemplate
    {
        int m_value;//13
        public AlwaysHitEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.AlwaysHit, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            int.TryParse(Reserveds[13], out m_value);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            //effect.SetReserved1(Order, m_value);
            effect.SetReserved3(Order, AttackStatusObserver.CreateAttackerHitObserver(s =>
            {
                switch (s.GetBaseStatus())
                {
                    case AttackStatus.Dodge:
                    case AttackStatus.Parry:
                    case AttackStatus.Block:
                    case AttackStatus.NormalHit:
                        effect.EndEffect();
                        return true;
                    default:
                        return false;
                }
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
