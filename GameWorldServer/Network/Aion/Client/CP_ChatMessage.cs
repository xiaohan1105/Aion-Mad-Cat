using Common.Network.Packets.Aion;
using GameWorldServer.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ChatMessage : ClientPacket
    {
        protected ChatType m_type;
        protected string m_message;

        public override void ReadProcessPacket()
        {
            m_type = (ChatType)ReadByte();
            m_message = ReadString();
        }

        public override void RunProcessPacket()
        {
            PlayerObject player = ((AionClientConnection)Connection).Player;
            if(!CommandService.HandleChatCommand(player, m_message))
            {
                player.CreatureController.SayAll(m_message, m_type);
            }
        }
    }
}
