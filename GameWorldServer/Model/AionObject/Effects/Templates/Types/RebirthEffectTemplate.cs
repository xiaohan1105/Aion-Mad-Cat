using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class RebirthEffectTemplate : AEffectTemplate
    {
        string m_unk1;//1
        byte m_percent;//2
        string m_unk3;//3
        string m_skillName;//6
        string m_unk7;//7
        MagicalElement m_elemental;//10
        public RebirthEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Rebirth, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            byte.TryParse(Reserveds[2], out m_percent);
            m_skillName = Utility.Normalize(Reserveds[6]);
            if (!Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)//TODO Rebirth
            {
                //((PlayerObject)effect.Effected).PlayerController.
            }
        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
