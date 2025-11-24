using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Friends.Enums;
using GameWorldServer.Model.Friends.Services;
using GameWorldServer.Model.Requests;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Friends.Requests
{
    public class AddFriendRequest : ARequestResponseHandler
    {
        public PlayerObject PlayerRequester => (PlayerObject)m_requester;
        public AddFriendRequest(PlayerObject requester) : base(requester)
        {

        }

        protected override void Accept(PlayerObject responser)
        {
            if (!responser.Online)
            {
                PlayerRequester.PlayerController.DisplayFriendSystemMessage(responser.Name, FriendSystemMessage.IsOffline);
                return;
            }
            if (responser.Friends.IsFull || PlayerRequester.Friends.IsFull)
                return;
            FriendService.MakeFriend(PlayerRequester, responser);
            PlayerRequester.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_BUDDYLIST_ADD_BUDDY_ACCEPTED(responser.Name));
        }

        protected override void Deny(PlayerObject responser)
        {
            PlayerRequester.PlayerController.DisplayFriendSystemMessage(responser.Name, FriendSystemMessage.Denied);
            PlayerRequester.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_BUDDYLIST_ADD_BUDDY_REJECTED(responser.Name));
            responser.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_BUDDYLIST_REQUEST_REJECTED(m_requester.Name));
        }
    }
}
