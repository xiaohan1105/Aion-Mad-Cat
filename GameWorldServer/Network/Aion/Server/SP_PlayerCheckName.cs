using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerCheckName : ServerPacket
    {
        PlayerCreateResponse _response;

        public SP_PlayerCheckName(PlayerCreateResponse response)
        {
            _response = response;
        }

        public override void WritePacket()
        {
            WriteByte((byte)_response);
        }
    }
}
