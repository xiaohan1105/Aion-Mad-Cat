using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_DropItem : ClientPacket
    {
        uint m_itemObjectId;
        public override void ReadProcessPacket()
        {
            m_itemObjectId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            ItemService.DeleteItem(Connection.AionConnection().Player, m_itemObjectId, ItemRemoveType.Discard);
        }
    }
}
