using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ReturnHomeEffectTemplate : AEffectTemplate
    {
        public ReturnHomeEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.ReturnHome, skillTemplate)
        {

        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)
                TeleportService.TeleportToBindPosition(effect.Effected as PlayerObject);
        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
