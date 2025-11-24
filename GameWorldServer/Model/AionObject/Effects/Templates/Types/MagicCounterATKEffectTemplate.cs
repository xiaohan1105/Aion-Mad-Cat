using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class MagicCounterATKEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2
        ushort m_maxValue;//5
        MagicalElement m_elemental;//10
        public MagicCounterATKEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.MagicCounterATK, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            ushort.TryParse(Reserveds[5], out m_maxValue);
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved3(Order, ActionObserver.CreateSkillAttackAction((character) =>
            {
                var value = effect.Effected.CreatureStats.MaxHealthPoint.Value / 100f * m_value;
                effect.Value = value < m_maxValue ? (int)value : m_maxValue;
                effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, effect.Value, effect.SkillTemplate.Type, StatAction.Damage, EffectType.SpellATK);
                effect.Effected.ObserverController.NotifyDotAttackedObservers(effect.Effector);
            }));
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.AddObserver((ActionObserver)effect.GetReserved3(Order));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.RemoveObserver((ActionObserver)effect.GetReserved3(Order));
        }
    }
}
