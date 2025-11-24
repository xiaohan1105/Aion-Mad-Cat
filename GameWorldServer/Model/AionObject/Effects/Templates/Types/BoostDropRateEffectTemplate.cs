using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class BoostDropRateEffectTemplate : AEffectTemplate
    {
        float m_percent;//2
        MagicalElement m_elemental;//10
        public BoostDropRateEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.BoostDropRate, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            float.TryParse(Reserveds[2], out m_percent);
            m_percent = m_percent / 100f;
            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect) => true;
        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject player)
            {
                player.DropBoostRation += m_percent;
            }
        }
        public override void EndEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject player)
            {
                player.DropBoostRation -= m_percent;
            }
        }
    }
}
