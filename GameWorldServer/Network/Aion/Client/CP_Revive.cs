using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Revive : ClientPacket
    {
        #region Variables
        protected ReviveType m_type;
        #endregion
        public override void ReadProcessPacket()
        {
            m_type = (ReviveType)ReadByte();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            if (!player.CreatureStats.AlreadyDespawn) return;

            player.PlayerController.Revive(m_type);
        }
    }
}
