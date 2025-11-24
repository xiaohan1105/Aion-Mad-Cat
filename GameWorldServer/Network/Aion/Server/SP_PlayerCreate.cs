using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerCreate : ServerPacket
    {
        PlayerTemplate character;
        PlayerCreateResponse response;

        public SP_PlayerCreate(PlayerTemplate character, PlayerCreateResponse response)
        {
            this.character = character;
            this.response = response;
        }
        public override void WritePacket()
        {
            WriteInt((int)response);
            if (response == PlayerCreateResponse.Success)
            {
                PlayerPacket.WritePlayerTemplate(this, character);
                Skip(260);
            }
            else
                Skip(752);
        }
    }
}
