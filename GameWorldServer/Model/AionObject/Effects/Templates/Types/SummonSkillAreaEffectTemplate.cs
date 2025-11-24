using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;
using MathCore;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SummonSkillAreaEffectTemplate : AEffectTemplate
    {
        int m_time;//4
        string m_npcName;//9
        public SummonSkillAreaEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SummonSkillArea, skillTemplate)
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
            SpawnService.SpawnSkillAreaNpc(effect.Effector, m_npcName, pos, m_time);//TODO Skill area xml ai
        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
