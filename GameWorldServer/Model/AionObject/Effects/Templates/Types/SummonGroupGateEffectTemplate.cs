using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;
using MathCore;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SummonGroupGateEffectTemplate : AEffectTemplate
    {
        int m_time;//2
        string m_npcName;//9
        public SummonGroupGateEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SummonGroupGate, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            m_npcName = Utility.Normalize(Reserveds[9]);

            if (!int.TryParse(Reserveds[2], out m_time)) m_time = 0;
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
            SpawnService.SpawnGroupGateNpc(effect.Effector, m_npcName, pos, m_time);//TODO Gate xml ai
        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}

