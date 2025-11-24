using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class MpAttackEffectTemplate : AEffectTemplate
    {

        bool m_percent;//6
        ushort m_delta;//8
        ushort m_value;//9
        MagicalElement m_elemental;//10
        public MpAttackEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.MpAttackInstant, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            bool.TryParse(Reserveds[6], out m_percent);

            ushort.TryParse(Reserveds[8], out m_delta);
            ushort.TryParse(Reserveds[9], out m_value);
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
