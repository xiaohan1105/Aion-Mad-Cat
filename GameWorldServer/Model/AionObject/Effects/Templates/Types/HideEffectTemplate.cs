using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Services;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Stats.Functions;
using System.Collections.Generic;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class HideEffectTemplate : AEffectTemplate
    {
        string m_unk1;//1
        byte m_speedPercent;//2
        byte m_buffCount;//3
        byte m_type;//4
        CreatureVisualState m_visualState;//7
        public HideEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Hide, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            byte.TryParse(Reserveds[2], out m_speedPercent);
            byte.TryParse(Reserveds[3], out m_buffCount);
            byte.TryParse(Reserveds[4], out m_type);
            m_visualState = (CreatureVisualState)byte.Parse(Reserveds[7]);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            List<AStatFunction> statFunctions = new List<AStatFunction>();
            statFunctions.Add(new StatPercentFunction(StatType.AllSpeed, -(100 - m_speedPercent)));
            effect.SetReserved2(Order, statFunctions);
            return true;
        }

        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.AddStat(effect, (List<AStatFunction>)effect.GetReserved2(Order));
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Invisible);
            effect.AbnormalState |= AbnormalState.Invisible;

            effect.Effected.CreatureController.CancelCast();

            effect.Effected.SetVisualState(m_visualState);
        
            //TODO Remove actions
        }

        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.CreatureStats.RemoveStat(effect);
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Invisible);
            
            effect.Effected.UnSetVisualState(m_visualState);

            //TODO Remove observer actions
        }
    }
}
