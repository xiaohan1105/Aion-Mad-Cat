using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SignetEffectTemplate : AEffectTemplate
    {
        byte m_signet;//5
        byte m_signetLvl;//6
        MagicalElement m_elemental;//10
        public SignetEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Signet, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            byte.TryParse(Reserveds[5], out m_signet);
            byte.TryParse(Reserveds[6], out m_signetLvl);
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect) 
        {
            effect.Signet = m_signet;
            effect.SignetLevel = m_signetLvl;
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
