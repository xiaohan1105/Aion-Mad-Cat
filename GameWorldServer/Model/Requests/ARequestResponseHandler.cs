using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.Requests
{
    public abstract class ARequestResponseHandler
    {
        #region Variables
        protected ACreatureObject m_requester;
        #endregion
        #region Properties
        public ACreatureObject Requester => m_requester;
        public virtual bool Moveable => true;
        #endregion
        protected ARequestResponseHandler(ACreatureObject requester)
        {
            m_requester = requester;
        }

        public void Handle(PlayerObject player, bool response)
        {
            if (response) Accept(player);
            else Deny(player);
        }
        protected abstract void Accept(PlayerObject responser);
        protected abstract void Deny(PlayerObject responser);
    }
}
