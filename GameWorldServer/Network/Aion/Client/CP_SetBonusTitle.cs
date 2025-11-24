using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SetBonusTitle : ClientPacket
    {
        #region Variables
        protected short m_titleId;
        #endregion
        public override void ReadProcessPacket()
        {
            m_titleId = ReadShort();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            player.PlayerController.ChangeBonusTitle(m_titleId);
        }
    }
}
