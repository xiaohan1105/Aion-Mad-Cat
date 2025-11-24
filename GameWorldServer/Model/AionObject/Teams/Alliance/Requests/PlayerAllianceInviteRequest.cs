using GameWorldServer.Model.AionObject.Teams.Alliance.Events;
using GameWorldServer.Model.AionObject.Teams.Alliance.Services;
using GameWorldServer.Model.AionObject.Teams.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Requests;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Alliance.Requests
{
    public class PlayerAllianceInviteRequest : ARequestResponseHandler
    {
        #region Prperties
        protected PlayerObject Inviter => (PlayerObject)m_requester;
        #endregion
        public PlayerAllianceInviteRequest(PlayerObject requester) : base(requester)
        {
        }

        protected override void Accept(PlayerObject responser)
        {
            Inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FORCE_ENTER_HIM(responser.Name));
            if (Inviter.PlayerParty?.InAlliance ?? false)
            {
                Inviter.PlayerParty.Alliance.OnEvent(new PlayerAllianceJoinedEvent(Inviter.PlayerParty.Alliance, responser));
            }
            else
            {
                PlayerAllianceService.CreateAlliance(Inviter, responser);
            }
        }

        protected override void Deny(PlayerObject responser)
        {
            Inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_ALLIANCE_HE_REJECT_INVITATION(responser.Name));
        }
    }
}
