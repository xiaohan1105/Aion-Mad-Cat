using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Services;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Factories;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SkillLauncherEffectTemplate : AEffectTemplate
    {
        string m_skillName;//1
        public SkillLauncherEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SkillLauncher, skillTemplate)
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
            //Ki probálni a skill use parancsot TODO
            EffectFactory.CreateEffect(m_skillName, effect.Effector, effect.Effected, effect.OwnerSkill)?.Initialize()?.ApplyEffect();
        }

        public override void EndEffect(SkillEffect effect)
        {
            
        }
    }
}
