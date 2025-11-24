using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class NoReduceSpellATKInstantEffectTemplate : AEffectTemplate
    {
        int _delta;//1
        int _value;//2
        bool m_percent;//6
        MagicalElement m_elemental;//10
        public NoReduceSpellATKInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.NoReduceSpellATKInstant, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            int.TryParse(Reserveds[1], out _delta);
            int.TryParse(Reserveds[2], out _value);

            bool.TryParse(Reserveds[6], out m_percent);

            if (Reserveds[10] == null || !Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            int damage = _value + _delta * effect.SkillLevel;
            int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
            int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
            AttackUtils.CalculateSpellResult(ref effect, damage, 0, 0, 0, accMod, CriticalProbMod2, critAddDmb, m_elemental, true);
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, effect.Value, effect.SkillTemplate.Type);
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
