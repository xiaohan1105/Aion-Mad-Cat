using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SummonHomingEffectTemplate : AEffectTemplate
    {
        bool m_unk2 = true;//2
        byte m_attackCount;//4
        int m_time;//5
        byte m_npcCount;//6
        string m_npcName;//9
        MagicalElement m_elemental;//10
        bool m_unk16 = false;//16
        public SummonHomingEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SummonHoming, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            if (!byte.TryParse(Reserveds[4], out m_attackCount)) m_attackCount = 0;
            if (!int.TryParse(Reserveds[5], out m_time)) m_time = 0;
            if (!byte.TryParse(Reserveds[6], out m_npcCount)) m_npcCount = 0;

            m_npcName = Utility.Normalize(Reserveds[9]);

            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            for (int i = 0; i < m_npcCount; i++)
            {
                SpawnService.SpawnHomingNpc(effect.Effector, m_npcName, effect.Effector.Level, m_attackCount, m_time);
            }
        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
