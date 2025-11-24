using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class CloseAerialEffectTemplate : AEffectTemplate
    {
        public CloseAerialEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.CloseAerial, skillTemplate)
        {

        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return effect.Effected.EffectController.IsAbnormalState(AbnormalState.OpenAerial);
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.SkillEffectStatus = SkillEffectStatus.CloseArial;

            effect.Effected.EffectController.RemoveType(EffectType.OpenAerial, true);
        }
        public override void EndEffect(SkillEffect effect)
        {
            
        }
    }
}
