using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using System;
using GameWorldServer.Model.Skills.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SubTypeBoostResistEffectTemplate : AEffectTemplate
    {
        ushort m_delta;//1
        ushort m_value;//2
        SkillSubType m_subType;//3
        #region Properties
        public SkillSubType SubType => m_subType;
        #endregion
        public SubTypeBoostResistEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SubTypeBoostResist, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out m_delta);
            ushort.TryParse(Reserveds[2], out m_value);
            Enum.TryParse(Reserveds[3], true, out m_subType);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved1(Order, m_value + m_delta * effect.SkillLevel);
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {

        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
