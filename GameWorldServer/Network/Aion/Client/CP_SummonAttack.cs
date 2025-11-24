using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SummonAttack : ClientPacket
    {
        #region Variables
        protected uint m_summonObjectId;
        protected uint m_targetObjectId;
        protected byte m_attackNo;
        protected short m_time;
        protected byte m_type;
        #endregion
        public override void ReadProcessPacket()
        {
            m_summonObjectId = ReadUInt();
            m_targetObjectId = ReadUInt();
            m_attackNo = ReadByte();
            m_time = ReadShort();
            m_type = ReadByte();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;

            if ((player.PlayerController.Summon?.ObjectId ?? 0) != m_summonObjectId)
            {
                Log.Warn($"Summon attack without active summon on {player.Name}");
                return;
            }
            var summon = player.PlayerController.Summon;
            if (summon.NearbyList.Contains(m_targetObjectId))
            {
                var visibleObject = summon.NearbyList[m_targetObjectId];
                if (visibleObject is ACreatureObject)
                {
                    summon.SummonAttackController.AttackTarget(visibleObject as ACreatureObject, m_attackNo, m_time, m_type);
                }
            }
        }
    }
}
