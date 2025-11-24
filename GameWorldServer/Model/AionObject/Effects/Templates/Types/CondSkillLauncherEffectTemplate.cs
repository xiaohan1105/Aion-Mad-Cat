using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Factories;
using System;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class CondSkillLauncherEffectTemplate : AEffectTemplate
    {
        bool m_percent;//1
        bool m_cons;//2
        string m_skillName;//3
        ushort m_value;//4
        HealType m_type;//13
        public CondSkillLauncherEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.CondSkillLauncher, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            bool.TryParse(Reserveds[1], out m_percent);
            bool.TryParse(Reserveds[2], out m_cons);
            m_skillName = Utility.Normalize(Reserveds[3]);
            ushort.TryParse(Reserveds[4], out m_value);
            if (Enum.TryParse(Reserveds[13], true, out m_type)) m_type = HealType.HP;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }

        public override void ApplyEffect(SkillEffect effect)
        {
            //Ki probálni a skill use parancsot TODO
            int value = GetValue(effect.Effected);
            if (value <= m_value)
            {
                EffectFactory.CreateEffect(m_skillName, effect.Effector, effect.Effected, effect.OwnerSkill)?.Initialize()?.ApplyEffect();
            }
        }

        public override void StartEffect(SkillEffect effect)
        {

        }

        public override void EndEffect(SkillEffect effect)
        {

        }
        private int GetValue(ACreatureObject creature)
        {
            switch (m_type)
            {
                case HealType.HP:
                    if (m_cons)
                    {
                        return creature.CreatureStats.HealthPoint;
                    }
                    if (m_percent)
                    {
                        return creature.CreatureStats.HealthPercent;
                    }
                    break;
                case HealType.MP:
                    if (m_cons)
                    {
                        return creature.CreatureStats.ManaPoint;
                    }
                    if (m_percent)
                    {
                        return creature.CreatureStats.ManaPercent;
                    }
                    break;
                case HealType.DP:
                    if (m_cons)
                    {
                        return creature.CreatureStats.HealthPoint;
                    }
                    if (m_percent)
                    {
                        return creature.CreatureStats.HealthPercent;
                    }
                    break;
                case HealType.FP:
                    if (m_cons)
                    {
                        return creature.CreatureStats.HealthPoint;
                    }
                    if (m_percent)
                    {
                        return creature.CreatureStats.HealthPercent;
                    }
                    break;
                default:
                    break;
            }
            return 0;
        }
    }
}
