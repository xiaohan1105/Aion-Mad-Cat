using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class PoisonEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//8
        ushort m_value;//9
        MagicalElement m_elemental;//10
        byte m_prob;//11
        public PoisonEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Poison, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[8], out m_delta);
            ushort.TryParse(Reserveds[9], out m_value);
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            byte.TryParse(Reserveds[11], out m_prob);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            var result = CalculateImmuniteEffect(effect, StatType.ArPoison, m_elemental);

            if (result)
            {
                int damage = m_value + m_delta * effect.SkillLevel;
                int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
                int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
                effect.SetReserved1(Order, AttackUtils.CalculateMagicalOverTimeSkillResult(ref effect, damage, 0, 0, accMod, CriticalProbMod2, critAddDmb, m_elemental));
                effect.AddPeriodicTask(Order, () =>
                {
                    effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, (int)effect.GetReserved1(Order), effect.SkillTemplate.Type, StatAction.Damage, EffectType, false);
                    effect.Effected.ObserverController.NotifyDotAttackedObservers(effect.Effector);
                }, CheckTime, CheckTime);
            }

            return result;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Poison);
            effect.AbnormalState |= AbnormalState.Poison;
            effect.StartPeriodicTask(Order);
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Poison);
            effect.RemovePeriodicTask(Order);
        }
    }
}
