using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    class CP_SummonEmotion : ClientPacket
    {
        EmotionType m_type;
        uint m_summonObjectId;
        public override void ReadProcessPacket()
        {
            m_summonObjectId = ReadUInt();
            m_type = (EmotionType)ReadByte();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;

            if ((player.PlayerController.Summon?.ObjectId ?? 0) != m_summonObjectId)
            {
                Log.Warn($"Summon emotion without active summon on {player.Name}");
                return;
            }
            var summon = player.PlayerController.Summon;

            switch (m_type)
            {
                case EmotionType.AttackMode:
                case EmotionType.AttackMode2:
                    player.SetState(CreatureState.Attack);
                    break;
                case EmotionType.RegularMode:
                case EmotionType.RegularMode2:
                    player.UnSetState(CreatureState.Attack);
                    break;
                default:
                    Log.Warn($"Unknow emotion type: {m_type}");
                    break;
            }
            summon.SendPacketNearbyObjects(new SP_Emotion(summon, m_type));
        }
    }
}
