using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_CostumSettings : ClientPacket
    {
        protected short m_display;
        protected DeniedStatus m_deny;

        public override void ReadProcessPacket()
        {
            m_display = ReadShort();
            m_deny = (DeniedStatus)ReadShort();
        }

        public override void RunProcessPacket()
        {
            var player = Connection.AionConnection().Player;
            player.PlayerController.UpdateCostumSettings(m_display, m_deny);
        }
    }
}
