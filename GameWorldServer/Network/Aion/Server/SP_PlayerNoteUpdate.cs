using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerNoteUpdate : ServerPacket
    {
        uint m_objectId;
        string m_note;

        public SP_PlayerNoteUpdate(uint objectId, string note)
        {
            m_objectId = objectId;
            m_note = note;
        }

        public override void WritePacket()
        {
            WriteUInt(m_objectId);
            WriteString(m_note);
        }
    }
}
