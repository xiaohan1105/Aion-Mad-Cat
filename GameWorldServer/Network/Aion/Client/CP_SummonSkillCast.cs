using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SummonSkillCast : ClientPacket
    {
        ushort m_skillId;
        byte m_skillLevel;
        uint m_summonObjectId;
        uint m_targetObjectId;
        public override void ReadProcessPacket()
        {
            m_summonObjectId = ReadUInt();
            m_skillId = ReadUShort();
            m_skillLevel = ReadByte();
            m_targetObjectId = ReadUInt();
            ReadInt();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;

            if ((player.PlayerController.Summon?.ObjectId ?? 0) != m_summonObjectId)
            {
                Log.Warn($"Summon skill without active summon on {player.Name}");
                return;
            }
            var summon = player.PlayerController.Summon;

            summon.CreatureController.UseSkill(m_targetObjectId, m_skillId, m_skillLevel);
        }
    }
}
