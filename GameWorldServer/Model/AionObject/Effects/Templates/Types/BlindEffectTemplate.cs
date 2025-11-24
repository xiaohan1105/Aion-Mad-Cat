using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using System;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using Common.Utilities;
using GameWorldServer.Model.Skills.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class BlindEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2
        MagicalElement m_elemental;//10
        public BlindEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Blind, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            var result = CalculateImmuniteEffect(effect, StatType.ArBlind, m_elemental);
            if (result)
            {
                effect.SetReserved3(Order, AttackStatusObserver.CreateAttackerObserver(s => Utility.Random.Next(100) <= m_value));
            }
            return result;
        }


        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Blind);
            effect.AbnormalState |= AbnormalState.Blind;

            effect.Effected.ObserverController.AddAttackCalculateObserver((AttackStatusObserver)effect.GetReserved3(Order));
        }

        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Blind);
            effect.Effected.ObserverController.RemoveAttackCalculateObserver((AttackStatusObserver)effect.GetReserved3(Order));
        }
    }
}
