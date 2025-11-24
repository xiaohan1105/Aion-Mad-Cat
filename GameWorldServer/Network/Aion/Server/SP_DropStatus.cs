using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_DropStatus : ServerPacket
    {
        uint m_dropNpcObjectId;
        DropStatus m_status;

        public SP_DropStatus(uint dropNpcObjectId, DropStatus status)
        {
            m_dropNpcObjectId = dropNpcObjectId;
            m_status = status;
        }

        public override void WritePacket()
        {
            WriteUInt(m_dropNpcObjectId);
            WriteByte((byte)m_status);
            WriteInt(0);
        }
    }
}
