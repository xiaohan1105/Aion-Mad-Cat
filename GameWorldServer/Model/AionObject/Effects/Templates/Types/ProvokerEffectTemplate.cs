using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Factories;
using System;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Helpers;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ProvokerEffectTemplate : AEffectTemplate
    {
        byte m_radius;//5
        MagicalElement m_elemental;//10
        //12 unk 100
        ProvokerTargetType m_targetType;//14
        //15 unk 0
        //16 unk 1
        string m_skillName;//17

        private HitType m_hitType;//reserved_cond1
        public ProvokerEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Provoker, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            byte.TryParse(Reserveds[5], out m_radius);
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            Enum.TryParse(Reserveds[14], true, out m_targetType);
            m_skillName = Utility.Normalize(Reserveds[17]);

            Enum.TryParse(ReservedCond1, true, out m_hitType);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            Action<ACreatureObject> action = (c) =>
            {
                var target = m_targetType == ProvokerTargetType.Me ? effect.Effector : c;
                if ((ReservedCond1Prob2 == 0 || Utility.ProbabilityInterval(ReservedCond1Prob1, ReservedCond1Prob2)) && (m_radius == 0 || GameMathHelper.IsInRange(effect.Effector, target, m_radius)))
                {
                    //Ki probálni a skill use parancsot TODO
                    EffectFactory.CreateEffect(m_skillName, effect.Effector, target, effect.OwnerSkill)?.Initialize()?.ApplyEffect();
                }
            };
            ActionObserver observer = null;
            switch (m_hitType)//TODO types
            {
                case HitType.EveryHit:
                    observer = ActionObserver.CreateDamagedAction(action);
                    break;
                case HitType.NormalHit:
                    observer = ActionObserver.CreateNormalAttackedAction(action);
                    break;
                case HitType.MagicalHit:
                    observer = ActionObserver.CreateMagicalAttackedAction(action);
                    break;
                case HitType.PhysicalHit:
                    observer = ActionObserver.CreatePhysicalAttackedAction(action);
                    break;
                case HitType.SkillHit:
                    observer = ActionObserver.CreateSkillAttackedAction(action);
                    break;
                case HitType.BackHit:
                    observer = ActionObserver.CreateAttackedAction((c) =>
                    {
                        var target = m_targetType == ProvokerTargetType.Me ? effect.Effector : c;
                        if (c.WorldPosition.Heading + 5 >= effect.Effector.WorldPosition.Heading && c.WorldPosition.Heading - 5 <= effect.Effector.WorldPosition.Heading)
                        {
                            if ((ReservedCond1Prob2 == 0 || Utility.ProbabilityInterval(ReservedCond1Prob1, ReservedCond1Prob2)) && (m_radius == 0 || GameMathHelper.IsInRange(effect.Effector, target, m_radius)))
                            {
                                //Ki probálni a skill use parancsot TODO
                                EffectFactory.CreateEffect(m_skillName, effect.Effector, target, effect.OwnerSkill)?.Initialize()?.ApplyEffect();
                            }
                        }
                    });
                    break;
                default:
                    break;
            }
            effect.SetReserved3(Order, observer);
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            if (effect.GetReserved3(Order) != null)
                effect.Effected.ObserverController.AddObserver((ActionObserver)effect.GetReserved3(Order));
        }

        public override void EndEffect(SkillEffect effect)
        {
            if (effect.GetReserved3(Order) != null)
                effect.Effected.ObserverController.RemoveObserver((ActionObserver)effect.GetReserved3(Order));
        }
    }
}
