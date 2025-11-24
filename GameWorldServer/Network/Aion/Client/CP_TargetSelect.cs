using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_TargetSelect : ClientPacket
    {
        protected uint m_targetObjectId;
        protected bool m_targetTarget;

        public override void ReadProcessPacket()
        {
            m_targetObjectId = ReadUInt();
            m_targetTarget = ReadBool();
        }

        public override void RunProcessPacket()
        {
            PlayerObject player = ((AionClientConnection)Connection).Player;
            VisibleObject target = null; 
            if (player.NearbyList.Contains(m_targetObjectId))
            {
                target = player.NearbyList[m_targetObjectId];
            }
            if (m_targetObjectId == player.ObjectId)
            {
                player.Controller.ChangeTarget(player);
            }
            else if (m_targetTarget)
            {
                if (target != null)
                {
                    player.Controller.ChangeTarget(target.Target);
                }
            }
            else
            {
                player.Controller.ChangeTarget(target);
            }
        }
    }
}
