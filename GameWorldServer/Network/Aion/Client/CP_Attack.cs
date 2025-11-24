using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Attack : ClientPacket
    {
        protected uint m_targetObjId;
        protected byte m_attackNo, m_type;
        protected short m_time;
        public override void ReadProcessPacket()
        {
            m_targetObjId = ReadUInt();
            m_attackNo = ReadByte();
            m_time = ReadShort();
            m_type = ReadByte();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            if (player.CreatureStats.AlreadyDespawn) return;

            if (player.NearbyList.Contains(m_targetObjId))
            {
                var visibleObject = player.NearbyList[m_targetObjId];
                if(visibleObject is ACreatureObject)
                {
                    player.PlayerAttackController.AttackTarget(visibleObject as ACreatureObject, m_attackNo, m_time, m_type);
                }
            }
        }
    }
}
