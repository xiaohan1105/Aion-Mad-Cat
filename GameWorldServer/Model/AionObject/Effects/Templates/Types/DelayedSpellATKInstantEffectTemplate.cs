using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class DelayedSpellATKInstantEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1 delta
        ushort m_value;//2 value
        ushort m_delay;//9 delay
        MagicalElement m_elemental;//10
        ushort m_unk11;//11 unk

        public DelayedSpellATKInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.DelayedSpellATKInstant, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            ushort.TryParse(Reserveds[9], out m_delay);

            if (Reserveds[10] == null || !Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;

            ushort.TryParse(Reserveds[11], out m_unk11);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            int damage = m_value + m_delta * effect.SkillLevel;
            int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
            int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
            AttackUtils.CalculateSpellResult(ref effect, damage, 0, 0, 0, accMod, CriticalProbMod2, critAddDmb, m_elemental);
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (m_delay > 0) effect.SetReserved2(Order, ThreadPoolManager.Schedule($"{effect.Effector.ObjectId}_{effect.Effected.ObjectId}_{effect.SkillId}_DelayedSpellATKInstantEffectTemplate", () =>
            {
                effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, effect.Value, effect.SkillTemplate.Type, StatAction.Damage, EffectType.SpellATK);
                effect.Effected.ObserverController.NotifyDotAttackedObservers(effect.Effector);
            }, m_delay));
        }
        public override void EndEffect(SkillEffect effect)
        {
            if (effect.GetReserved2(Order) != null) ((SimpleTask)effect.GetReserved2(Order)).Deactivate();
        }
    }
}
