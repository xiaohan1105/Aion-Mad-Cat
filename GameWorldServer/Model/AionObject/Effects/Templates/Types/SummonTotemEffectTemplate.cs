using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;
using MathCore;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SummonTotemEffectTemplate : AEffectTemplate
    {
        int m_time;//4
        string m_npcName;//9
        public SummonTotemEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SummonTotem, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            if (!int.TryParse(Reserveds[4], out m_time)) m_time = 0;

            m_npcName = Utility.Normalize(Reserveds[9]);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            var pos = effect.TargetLocation;
            if (pos == Vector3F.Zero)
            {
                pos = effect.Effected.WorldPosition.Position;
            }
            SpawnService.SpawnTotemNpc(effect.Effector, m_npcName, pos, m_time);//TODO Totem xml ai
        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
