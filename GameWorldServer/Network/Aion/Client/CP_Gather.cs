using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Gather : ClientPacket
    {
        bool m_start;
        public override void ReadProcessPacket()
        {
            m_start = ReadUInt() == 0;
        }

        public override void RunProcessPacket()
        {
            var player = Connection.AionConnection().Player;
            if (player.Target is GatherObject && player.Target.WorldPosition.Spawned)
            {
                var gather = player.Target as GatherObject;
                if (m_start)
                    gather.GatherController.Gathering(player);
                else
                    gather.GatherController.FinishGathering(player);
            }
        }
    }
}
