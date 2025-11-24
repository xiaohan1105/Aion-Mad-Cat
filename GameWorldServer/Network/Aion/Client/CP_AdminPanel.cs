using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_AdminPanel : ClientPacket
    {
        protected string m_command;

        public override void ReadProcessPacket()
        {
            m_command = ReadString();
        }

        public override void RunProcessPacket()
        {
            PlayerObject admin = ((AionClientConnection)Connection).Player;
            CommandService.HandleChatCommand(admin, m_command, true);
        }
    }
}
