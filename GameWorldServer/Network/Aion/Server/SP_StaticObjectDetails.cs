using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Static;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_StaticObjectDetails : ServerPacket
    {
        AStaticObject m_object;

        public SP_StaticObjectDetails(AStaticObject @object)
        {
            m_object = @object;
        }

        public override void WritePacket()
        {
            WritePosition(m_object.WorldPosition.Position);
            WriteUInt(m_object.ObjectId);
            WriteInt(m_object.EditorId);
            WriteInt(m_object.ModelId);

            WriteShort(m_object.State);

            WriteByte(m_object.WorldPosition.Heading);
            WriteInt(m_object.NameId);

            WriteInt(0);
            WriteShort(0);

            WriteByte(100);
        }
    }
}
