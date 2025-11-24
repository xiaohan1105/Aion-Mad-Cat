using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System;

namespace GameWorldServer.Model.Expirable
{
    public interface IExpirable
    {
        public DateTime ExpireTime { get; }
        public void ExpireEnd(PlayerObject player);
        public bool CanExpireNow { get; }
    }
}
