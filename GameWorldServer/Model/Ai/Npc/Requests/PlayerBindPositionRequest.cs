using Common.Helpers;
using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Requests;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Ai.Npc.Requests
{
    public class PlayerBindPositionRequest : ARequestResponseHandler
    {
        public PlayerBindPositionRequest(ACreatureObject requester) : base(requester)
        {

        }

        protected override void Accept(PlayerObject responser)
        {
            if (m_requester.WorldPosition.WorldId != responser.WorldPosition.WorldId) return;

            //TODO price

            responser.PlayerController.ChangeBindPosition(responser.WorldPosition);
            responser.PlayerController.OnUpdatePlayerLevel(PlayerLevelChangeType.BindPosition);
            responser.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_DEATH_REGISTER_RESURRECT_POINT(""));
        }

        protected override void Deny(PlayerObject responser)
        {
            
        }
    }
}
