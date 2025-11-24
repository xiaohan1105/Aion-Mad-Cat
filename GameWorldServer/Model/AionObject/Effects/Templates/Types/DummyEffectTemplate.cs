using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class DummyEffectTemplate : AEffectTemplate
    {
        public DummyEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Dummy, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            //TODO Dummy
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {

        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
