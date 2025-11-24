using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Services;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SummonEffectTemplate : AEffectTemplate
    {
        bool m_unk2 = true;//2
        bool m_unk3 = true;//3
        int m_time;//4
        string m_npcName;//9
        MagicalElement m_elemental;//10
        StatType m_unk13;
        StatType m_unk14;
        bool m_unk16 = false;//16
        public SummonEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Summon, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            m_npcName = Utility.Normalize(Reserveds[9]);

            if (!int.TryParse(Reserveds[4], out m_time)) m_time = 0;

            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)
            {
                SummonService.CreateSummon(effect.Effected as PlayerObject, m_npcName, effect.SkillId, effect.SkillLevel, m_time);
            }
        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
