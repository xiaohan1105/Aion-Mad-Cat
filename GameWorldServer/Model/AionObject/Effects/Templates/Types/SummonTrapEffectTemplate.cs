using Common.Helpers;
using Common.Utilities;
using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;
using MathCore;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SummonTrapEffectTemplate : AEffectTemplate
    {
        bool m_unk2 = true;//2
        bool m_unk3 = true;//3
        int m_time;//4
        byte m_maxCount;//8
        string m_npcName;//9
        MagicalElement m_elemental;//10
        bool m_unk16 = false;//16
        public SummonTrapEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SummonTrap, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            m_npcName = Utility.Normalize(Reserveds[9]);

            if (!int.TryParse(Reserveds[4], out m_time)) m_time = 0;

            if (!byte.TryParse(Reserveds[8], out m_maxCount)) m_maxCount = 1;

            if (Enum.TryParse(Reserveds[10], true, out m_elemental)) m_elemental = MagicalElement.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            var pos = effect.OwnerSkill.TargetLocation;
            if (pos == Vector3F.Zero)
            {
                pos = new Vector3F(effect.Effected.WorldPosition.Position);
                var rad = MathHelper.DegreeToRadian(GameMathHelper.HeadingToDegree(effect.Effector.WorldPosition.Heading));
                pos.X += MathF.Cos(rad) * 2;
                pos.Y += MathF.Sin(rad) * 2;
            }
            if (m_maxCount >= effect.Effector.CreatureController.TrapCount)
            {
                effect.Effector.CreatureController.FirstTrap.Controller.Delete();
            }
            SpawnService.SpawnTrapNpc(effect.Effector, m_npcName, pos, m_time);//TODO Hide state change by npc
        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
