using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ReturnPointEffectTemplate : AEffectTemplate
    {
        public ReturnPointEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.ReturnPoint, skillTemplate)
        {

        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return effect.ItemTemplate.ReturnAlias != null && effect.ItemTemplate.ReturnWorldid != 0;
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)
                TeleportService.TeleportToAlias(effect.Effected as PlayerObject, effect.ItemTemplate.ReturnAlias, effect.ItemTemplate.ReturnWorldid);
        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
