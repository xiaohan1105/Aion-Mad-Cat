using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_PlayerNote : ClientPacket
    {
        string m_note;
        public override void ReadProcessPacket()
        {
            m_note = ReadString();
        }
        public override void RunProcessPacket()
        {
            PlayerService.ChangeNote(Connection.AionConnection().Player, m_note);
        }
    }
}
