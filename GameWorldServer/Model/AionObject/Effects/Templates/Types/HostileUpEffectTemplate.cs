using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class HostileUpEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2

        public HostileUpEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.HostileUp, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved1(Order, m_value + m_delta * effect.SkillLevel);
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effected.AttackController.AddHatePoint(effect.Effector, (int)effect.GetReserved1(Order));
        }
        public override void StartEffect(SkillEffect effect)
        {
            
        }
        public override void EndEffect(SkillEffect effect)
        {
            
        }
    }
}
