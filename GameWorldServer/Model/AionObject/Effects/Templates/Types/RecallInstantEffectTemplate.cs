using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Requests;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using MathCore;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class RecallInstantEffectTemplate : AEffectTemplate
    {
        public RecallInstantEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.RecallInstant, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject player)
            {
                if (player.IsInCombatMode) return false;

                if (player.WorldPosition.WorldId == effect.Effector.WorldPosition.WorldId && !effect.Effector.WorldPosition.IsInstance)
                {
                    effect.TargetLocation = effect.Effector.WorldPosition.Position;
                    effect.TargetHeading = effect.Effector.WorldPosition.Heading;
                    return true;
                }
            }
            return false;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject player)
            {
                player.PlayerController.Request(SP_QuestionDialog.STR_SUMMON_PARTY_DO_YOU_ACCEPT_REQUEST, new RecallInstantRequest(effect.Effector as PlayerObject, effect.TargetLocation, effect.TargetHeading), 0, effect.Effector.Name, "Summon Group Member", 30);
            }
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
    class RecallInstantRequest : ARequestResponseHandler
    {
        #region Variables
        Vector3F m_position;
        byte m_heading;
        #endregion
        public RecallInstantRequest(PlayerObject requester, Vector3F position, byte heading) : base(requester)
        {
            m_position = position;
            m_heading = heading;
        }

        protected override void Accept(PlayerObject responser)
        {
            TeleportService.TeleportTo(responser, Requester.WorldPosition.WorldId, m_position, m_heading, Requester.WorldPosition.InstanceId);
        }

        protected override void Deny(PlayerObject responser)
        {
            if (Requester is PlayerObject player)
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_Recall_Rejected_EFFECT(responser.Name));
            responser.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_Recall_Rejected_EFFECT(Requester.Name));
        }
    }
}
