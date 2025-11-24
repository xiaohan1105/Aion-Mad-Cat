using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SearchEffectTemplate : AEffectTemplate
    {
        CreatureSeeState m_seeState;//7

        public SearchEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Search, skillTemplate)
        {
            
        }
        public override void InitializeEffectTemplate()
        {
            m_seeState = (CreatureSeeState)byte.Parse(Reserveds[7]);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.SetSeeState(m_seeState);
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.UnSetSeeState(m_seeState);
        }
    }
}
