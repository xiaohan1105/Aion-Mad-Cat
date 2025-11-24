using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class RootEffectTemplate : AEffectTemplate
    {
        byte m_unk01;//1
        byte m_prob;//2
        bool m_unk6;//6
        MagicalElement m_elemental;//10
        byte m_unk11;//11
        byte m_unk12;//12
        public RootEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Root, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            byte.TryParse(Reserveds[2], out m_prob);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            var result = CalculateImmuniteEffect(effect, StatType.ArRoot, m_elemental);

            if (result)
            {
                effect.SetReserved3(Order, ActionObserver.CreateAttackedAction((character) =>
                {
                    if (Utility.Random.Next(100) >= m_prob)
                    {
                        effect.Effected.EffectController.RemoveEffect(effect.SkillTemplate.Id);
                    }
                }));
            }

            return result;
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.MoveController.StopMove();
            effect.Effected.EffectController.SetAbnormalState(AbnormalState.Root);
            effect.AbnormalState |= AbnormalState.Root;

            effect.Effected.SendPacketNearbyObjects(new SP_CreatureImmobilize(effect.Effected), true);

            effect.Effected.ObserverController.AddObserver((ActionObserver)effect.GetReserved3(Order));
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.EffectController.UnSetAbnormalState(AbnormalState.Root);
            effect.Effected.ObserverController.RemoveObserver((ActionObserver)effect.GetReserved3(Order));
        }
    }
}
