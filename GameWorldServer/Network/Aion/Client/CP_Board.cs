using Common.Network.Packets.Aion;
using GameWorldServer.Model.Borad.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Board : ClientPacket
    {
        bool m_dropDice;
        bool m_regularDrop;
        public override void ReadProcessPacket()
        {
            m_dropDice = ReadBool();
            if (m_dropDice)
                m_regularDrop = ReadBool();
        }

        public override void RunProcessPacket()
        {
            var player = Connection.AionConnection().Player;

            if (m_dropDice)
            {
                BoardService.DropDice(player, !m_regularDrop);
            }
            else
            {
                BoardService.BoardManualReset(player);
            }
        }
    }
}
