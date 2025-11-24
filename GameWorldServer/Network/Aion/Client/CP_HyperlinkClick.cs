using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_HyperlinkClick : ClientPacket
    {
        uint m_targetObjectId;
        short m_hyperLinkId;
        int m_questId;
        public override void ReadProcessPacket()
        {
            m_targetObjectId = ReadUInt();
            m_hyperLinkId = ReadShort();
            int unk1 = ReadShort();//extended Reward Index
            int unk2 = ReadShort();//new 5.6
            int unk3 = ReadShort();//Last page
            m_questId = ReadInt();
            int unk4 = ReadShort();//4.7.0.7
            int unkr5 = 0;
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            if (player.NearbyList.Contains(m_targetObjectId))
            {
                var target = player.NearbyList[m_targetObjectId];
                if(target is ACreatureObject)
                {
                    ((ACreatureObject)target).CreatureController.OnHyperlinkClick(player, m_hyperLinkId, m_questId);
                }
            }
            else if (m_questId != 0)
            {
                player.CreatureController.OnHyperlinkClick(player, m_hyperLinkId, m_questId);
            }
        }
    }
}
