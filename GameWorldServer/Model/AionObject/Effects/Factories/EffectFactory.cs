using GameWorldServer.Data;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.AionObject.Effects.Factories
{
    public class EffectFactory
    {
        public static SkillEffect CreateEffect(SkillObject ownerSkill, ACreatureObject effected)
        {
            return new SkillEffect((uint)GameIdFactory.Instance.NextId(GameIdStorageType.SkillEffects), ownerSkill, ownerSkill.Template, ownerSkill.Effector, effected, ownerSkill.SkillLevel);
        }
        public static SkillEffect CreateEffect(string skillName, ACreatureObject effector, ACreatureObject effected, SkillObject ownerSkill, ushort skillLevel = 1)
        {
            if (!DataManager.Instance.SkillTemplates.Contains(skillName)) return null;
            return CreateEffect(DataManager.Instance.SkillTemplates[skillName], effector, effected, ownerSkill, skillLevel);
        }
        public static SkillEffect CreateEffect(int skillId, ACreatureObject effector, ACreatureObject effected, SkillObject ownerSkill, ushort skillLevel = 1)
        {
            if (!DataManager.Instance.SkillTemplates.Contains(skillId)) return null;
            return CreateEffect(DataManager.Instance.SkillTemplates[skillId], effector, effected, ownerSkill, skillLevel);
        }
        public static SkillEffect CreateEffect(SkillTemplate template, ACreatureObject effector, ACreatureObject effected, SkillObject ownerSkill, ushort skillLevel = 1)
        {
            return new SkillEffect((uint)GameIdFactory.Instance.NextId(GameIdStorageType.SkillEffects), ownerSkill, template, effector, effected, skillLevel);
        }
    }
}
