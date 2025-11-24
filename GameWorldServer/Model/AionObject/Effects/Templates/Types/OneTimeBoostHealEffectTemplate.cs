using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Functions;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class OneTimeBoostHealEffectTemplate : AEffectTemplate
    {
        private int m_value;//reserved4
        public OneTimeBoostHealEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.OneTimeBoostHealEffect, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            int.TryParse(Reserveds[4], out m_value);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved2(Order, new AStatFunction[] { new StatAddFunction(Stats.Enums.StatType.HealSkillBoost, m_value) });
            effect.SetReserved3(Order, ActionObserver.CreateHealAction((healed) => EndEffect(effect)));
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.ObserverController.AddObserver((ActionObserver)effect.GetReserved3(Order));
            effect.Effected.CreatureStats.AddStat(effect, (AStatFunction[])effect.GetReserved2(Order));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.RemoveStat(effect);
            effect.Effected.ObserverController.RemoveObserver((ActionObserver)effect.GetReserved3(Order));
        }
    }
}
