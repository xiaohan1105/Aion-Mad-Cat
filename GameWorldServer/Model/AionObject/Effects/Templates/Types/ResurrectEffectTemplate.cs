using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class ResurrectEffectTemplate : AEffectTemplate
    {
        string m_penaltySkillName;//6
        byte m_penaltySkillLevel;//7
        public ResurrectEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Resurrect, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            m_penaltySkillName = Utility.Normalize(Reserveds[6]);
            byte.TryParse(Reserveds[7], out m_penaltySkillLevel);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SubEffect = EffectFactory.CreateEffect(m_penaltySkillName, effect.Effector, effect.Effected, effect.OwnerSkill, m_penaltySkillLevel)?.Initialize();
            effect.SetReserved3(Order, ActionObserver.CreateReviveAction(() =>
            {
                effect.SubEffect?.ApplyEffect();
                effect.Effected.ObserverController.RemoveObserver((ActionObserver)effect.GetReserved3(Order));
            }));
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)
            {
                ((PlayerObject)effect.Effected).PlayerController.OnResurrect(effect.Effector.Name, effect.SkillId);
                effect.Effected.ObserverController.AddObserver((ActionObserver)effect.GetReserved3(Order));
            }
        }

        public override void EndEffect(SkillEffect effect)
        {
            
        }
    }
}
