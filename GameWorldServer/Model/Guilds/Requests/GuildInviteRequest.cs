using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Guilds.Enums;
using GameWorldServer.Model.Requests;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Guilds.Requests
{
    public class GuildInviteRequest : ARequestResponseHandler
    {
        #region Prperties
        protected PlayerObject Inviter => (PlayerObject)m_requester;
        #endregion
        public GuildInviteRequest(PlayerObject requester) : base(requester)
        {
        }

        protected override void Accept(PlayerObject responser)
        {
            var guild = Inviter.Guild;
            guild.AddMember(responser);
            guild.AddHistory(responser.Name, GuildHistoryType.Join);
        }

        protected override void Deny(PlayerObject responser)
        {
            Inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_INVITE_HE_REJECTED_INVITATION(responser.Name));
        }
    }
}
