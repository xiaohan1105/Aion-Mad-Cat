using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Cutscene : ServerPacket
    {
        bool m_movie;
        short m_sceneId;
        uint m_objectId;
        uint m_id;
        int m_restrictionId;

        public SP_Cutscene(short sceneId, bool movie = false, uint id = 0, int restrictionId = 0, uint objectId = 0)
        {
            m_sceneId = sceneId;
            m_movie = movie;
            m_id = id;
            m_restrictionId = restrictionId;
            m_objectId = objectId;
        }

        public override void WritePacket()
        {
            WriteBool(m_movie);
            WriteUInt(m_objectId);
            WriteUInt(m_id);
            WriteShort(m_sceneId);
            WriteInt(m_restrictionId);
        }
    }
}
