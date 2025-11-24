using Common.Network.Packets.Aion;
using GameWorldServer.Model.Craft.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Craft : ClientPacket
    {
        uint m_itemObjectId;
        int m_recipeId;
        uint m_targetObjectId;
        short m_materialCount;
        byte m_type;
        public override void ReadProcessPacket()
        {
            byte unk = ReadByte();
            m_itemObjectId = ReadUInt();
            m_recipeId = ReadInt();
            m_targetObjectId = ReadUInt();
            m_materialCount = ReadShort();
            m_type = ReadByte();
            for (int i = 0; i < m_materialCount; i++)
            {
                ReadInt();
                ReadLong();
            }
        }

        public override void RunProcessPacket()
        {
            var player = Connection.AionConnection().Player;
            CraftService.StartCraft(player, m_recipeId, m_targetObjectId, m_type);
        }
    }
}
