using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class FearEffectTemplate : AEffectTemplate
    {
        byte m_unk1;//1 0
        byte m_prob;//2
        MagicalElement m_elemental;//10
        byte m_unk11;//11 100
        byte m_unk12;//12 150
        public FearEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Fear, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            byte.TryParse(Reserveds[2], out m_prob);
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            var result = CalculateImmuniteEffect(effect, StatType.ArFear, m_elemental);
            if (result && m_prob < 100)
            {
                effect.SetReserved3(Order, ActionObserver.CreateAttackedAction(s => { if (Utility.Random.Next(100) <= m_prob) effect.EndEffect(); }));
            }
            return result;
        }


        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Fear);
            effect.AbnormalState |= AbnormalState.Fear;

            if (m_prob < 100)
                effect.Effected.ObserverController.AddObserver((ActionObserver)effect.GetReserved3(Order));
        }

        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Fear);

            if (m_prob < 100)
                effect.Effected.ObserverController.RemoveObserver((ActionObserver)effect.GetReserved3(Order));
        }
    }
}
