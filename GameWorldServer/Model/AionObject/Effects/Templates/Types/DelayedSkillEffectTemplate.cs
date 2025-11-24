using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Services;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Factories;
namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class DelayedSkillEffectTemplate : AEffectTemplate
    {
        string m_skillName;//1
        public DelayedSkillEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.DelayedSkill, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            m_skillName = Utility.Normalize(Reserveds[1]);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            ThreadPoolManager.Schedule($"DelayedSkill_{effect.ObjectId}", () => EffectFactory.CreateEffect(m_skillName, effect.Effector, effect.Effected, effect.OwnerSkill)?.Initialize()?.ApplyEffect(), effect.RemainTime);
        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
