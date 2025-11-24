using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_CostumSettings : ServerPacket
    {
        #region Variables
        protected ACreatureObject m_creature;
        #endregion
        public SP_CostumSettings(ACreatureObject creature)
        {
            m_creature = creature;
        }
        public override void WritePacket()
        {
            WriteUInt(m_creature.ObjectId);
            if (m_creature is PlayerObject)
            {
                WriteBool(true);
                var player = m_creature as PlayerObject;
                WriteShort(player.ClientSetting.Display); // Display Permission
                WriteShort((short)player.ClientSetting.Deny); // Deny permission
            }
            else
            {
                WriteBool(false);
                WriteShort((short)m_creature.Type);
                WriteShort(0);
            }
        }
    }
}
