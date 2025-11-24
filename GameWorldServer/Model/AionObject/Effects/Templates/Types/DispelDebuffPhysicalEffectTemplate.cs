using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class DispelDebuffPhysicalEffectTemplate : AEffectTemplate
    {
        byte m_deltaCount;//1
        byte m_count;//2
        MagicalElement m_elemental;//10
        byte m_dispelLevel;//16
        byte m_deltaCancelRate;//17
        byte m_cancelRate;//18
        public DispelDebuffPhysicalEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.DispelDebuffPhysical, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            byte.TryParse(Reserveds[1], out m_deltaCount);
            byte.TryParse(Reserveds[2], out m_count);

            Enum.TryParse(Reserveds[10], true, out m_elemental);
            byte.TryParse(Reserveds[16], out m_dispelLevel);
            byte.TryParse(Reserveds[17], out m_deltaCancelRate);
            byte.TryParse(Reserveds[18], out m_cancelRate);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.RemoveDispelCategory(DispelCategory.DebuffPhy, SkillTargetSlot.Debuff, m_dispelLevel, m_count + m_deltaCount * effect.SkillLevel, m_cancelRate + m_deltaCancelRate * effect.SkillLevel);
        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
