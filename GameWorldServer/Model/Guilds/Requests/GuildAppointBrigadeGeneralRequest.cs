using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Requests;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Guilds.Requests
{
    public class GuildAppointBrigadeGeneralRequest : ARequestResponseHandler
    {
        #region Prperties
        protected PlayerObject Inviter => (PlayerObject)m_requester;
        #endregion
        public GuildAppointBrigadeGeneralRequest(PlayerObject requester) : base(requester)
        {
        }

        protected override void Accept(PlayerObject responser)
        {
            Inviter.Guild.AppointBrigadeGeneral(Inviter, responser);
        }

        protected override void Deny(PlayerObject responser)
        {
            Inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_CHANGE_MASTER_HE_DECLINE_YOUR_OFFER(responser.Name));
        }
    }
}
