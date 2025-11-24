using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SleepEffectTemplate : AEffectTemplate
    {
        MagicalElement m_elemental;//10
        public SleepEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Sleep, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            var result = CalculateImmuniteEffect(effect, StatType.ArSleep, m_elemental);

            if (result)
            {
                effect.SetReserved3(Order, ActionObserver.CreateDamagedAction((character) =>
                {
                    if (Utility.Random.Next(100) > 100)
                    {
                        effect.Effected.EffectController.RemoveEffect(effect.SkillTemplate.Id);
                    }
                }));
            }

            return result;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.CreatureController.CancelCast();
            effect.Effected.MoveController.StopMove();
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Sleep);
            effect.AbnormalState |= AbnormalState.Sleep;

            effect.Effected.ObserverController.AddObserver((ActionObserver)effect.GetReserved3(Order));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Sleep);
            effect.Effected.ObserverController.RemoveObserver((ActionObserver)effect.GetReserved3(Order));
        }
    }
}
