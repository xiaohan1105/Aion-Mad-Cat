using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_CompoundItem : ClientPacket
    {
        #region Variables
        uint m_itemObjectId;
        uint m_compoundObjId;
        #endregion
        public override void ReadProcessPacket()
        {
            ReadUInt();
            m_itemObjectId = ReadUInt();
            m_compoundObjId = ReadUInt();
        }
        public override void RunProcessPacket()
        {
            ItemEnchantmentService.CompoundItem(Connection.AionConnection().Player, m_itemObjectId, m_compoundObjId);
        }
    }
}
