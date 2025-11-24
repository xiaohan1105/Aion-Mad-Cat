using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_LevelLoaded : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            
        }

        public override void RunProcessPacket()
        {
            Connection.AionConnection().Player.PlayerController.OnEnterLevel();
        }
    }
}
