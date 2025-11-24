using Common.Network.Packets.Aion;
using GameWorldServer.Model.Borad.Services;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Board : ServerPacket
    {
        int m_droppedNumber;

        public SP_Board(int droppedNumber)
        {
            m_droppedNumber = droppedNumber;
        }

        public override void WritePacket()
        {
            var board = Connection.AionConnection().Player.Board;

            WriteInt(board.TableId);
            WriteInt(board.Position);
            WriteLong(board.BoradMask);
            WriteInt(board.FreeDices);
            WriteInt(board.Dices);
            WriteInt(board.ResetCount);
            var time = BoardService.Instance.ResetTimeSec;
            WriteLong(time);
            WriteLong(time);
            WriteInt(m_droppedNumber);
        }
    }
}
