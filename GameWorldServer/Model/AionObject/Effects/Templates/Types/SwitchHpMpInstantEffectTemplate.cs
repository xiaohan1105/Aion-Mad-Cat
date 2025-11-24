using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SwitchHpMpInstantEffectTemplate : AEffectTemplate
    {
        ushort m_hpDelta;//1
        ushort m_hpValue;//2
        ushort m_mpDelta;//3
        ushort m_mpValue;//4
        public SwitchHpMpInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SwitchHpMpInstant, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_hpDelta);
            ushort.TryParse(Reserveds[2], out m_hpValue);

            ushort.TryParse(Reserveds[3], out m_mpDelta);
            ushort.TryParse(Reserveds[4], out m_mpValue);
        }

        public override bool CalculateEffect(SkillEffect effect) => true;
        public override void ApplyEffect(SkillEffect effect)
        {
            var currentHp = effect.Effected.CreatureStats.HealthPoint;
            var currentMp = effect.Effected.CreatureStats.ManaPoint;

            int addHp = (int)(currentHp * (m_hpValue + m_hpDelta * effect.SkillLevel) / 100f);
            int addMp = (int)(currentMp * (m_mpValue + m_mpDelta * effect.SkillLevel) / 100f);

            effect.Effected.CreatureStats.IncreaseHealthPoint(StatAction.NaturalHp, addMp - currentHp);
            effect.Effected.CreatureStats.IncreaseManaPoint(StatAction.NaturalMp, addHp - currentMp);
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
