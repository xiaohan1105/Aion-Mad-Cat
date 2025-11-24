using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_TargetSelected : ServerPacket
    {
        uint m_targetObjectId = 0;
        short m_level = 0;
        int m_maxHp = 0, m_maxMp = 0, m_currentHp = 0, m_currentMp = 0;

        public SP_TargetSelected(PlayerObject player)
        {
            VisibleObject visibleObject = player.Target;
            if(visibleObject != null)
            {
                m_targetObjectId = visibleObject.ObjectId;
                if (visibleObject is ACreatureObject)
                {
                    ACreatureObject creature = visibleObject as ACreatureObject;
                    m_level = creature.Level;
                    m_maxHp = creature.CreatureStats.MaxHealthPoint.Value;
                    m_currentHp = creature.CreatureStats.HealthPoint;
                    if (visibleObject is PlayerObject)
                    {
                        m_maxMp = creature.CreatureStats.MaxManaPoint.Value;
                        m_currentMp = creature.CreatureStats.ManaPoint;
                    }
                }
            }
        }

        public override void WritePacket()
        {
            WriteUInt(m_targetObjectId);
            WriteShort(m_level);
            WriteInt(m_maxHp);
            WriteInt(m_currentHp);
            WriteInt(m_maxMp);
            WriteInt(m_currentMp);
        }
    }
}
