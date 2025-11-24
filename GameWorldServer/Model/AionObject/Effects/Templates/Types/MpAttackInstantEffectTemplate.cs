using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class MpAttackInstantEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2
        bool m_percent;//6 ?
        MagicalElement m_elemental;//10
        public MpAttackInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.MpAttackInstant, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);

            bool.TryParse(Reserveds[6], out m_percent);
            if (Reserveds[10] == null || !Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.Value = m_value + m_delta * effect.SkillLevel;
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.ReduceManaPoint(effect.Value, m_percent);
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
