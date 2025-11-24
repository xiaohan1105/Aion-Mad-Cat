using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_DropItems : ServerPacket
    {
        NpcObject m_dropNpcObject;

        public SP_DropItems(NpcObject dropNpcObject)
        {
            m_dropNpcObject = dropNpcObject;
        }

        public override void WritePacket()
        {
            var playerId = Connection.AionConnection().Player.ObjectId;
            WriteUInt(m_dropNpcObject.ObjectId);
            WriteByte((byte)m_dropNpcObject.RegistedDropItems.Count(d => d != null && (d.IsFree || d.ContainsPlayer(playerId))));
            foreach (var item in m_dropNpcObject.RegistedDropItems)
            {
                if (item != null && (item.IsFree || item.ContainsPlayer(playerId)))
                {
                    WriteByte(item.Index);
                    WriteByte(0);
                    WriteShort(0);
                    WriteInt(item.ItemId);
                    WriteUInt(item.Count);
                    WriteShort(0);
                    WriteByte(0);
                    WriteBool(item.QuestItem);
                }
            }
        }
    }
}
