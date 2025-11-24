using GameWorldServer.Model.AionObject.Teams.Party.Events;
using GameWorldServer.Model.AionObject.Teams.Party.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Requests;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Teams.Party.Requests
{
    public class PlayerPartyInviteRequest : ARequestResponseHandler
    {
        #region Prperties
        protected PlayerObject Inviter => (PlayerObject)m_requester;
        #endregion
        public PlayerPartyInviteRequest(PlayerObject requester) : base(requester)
        {
        }

        protected override void Accept(PlayerObject responser)
        {
            Inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_INVITED_HIM(responser.Name));
            if (Inviter.PlayerParty != null)
            {
                Inviter.PlayerParty.OnEvent(new PlayerPartyJoinedEvent(Inviter.PlayerParty, responser));
            }       
            else
            {
                PlayerPartyService.CreateParty(Inviter, responser);
            }
        }

        protected override void Deny(PlayerObject responser)
        {
            Inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_PARTY_HE_REJECT_INVITATION(responser.Name));
        }
    }
}
