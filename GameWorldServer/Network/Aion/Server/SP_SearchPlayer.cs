using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SearchPlayer : ServerPacket
    {
        ICollection<PlayerObject> m_result;

        public SP_SearchPlayer(ICollection<PlayerObject> result)
        {
            m_result = result;
        }

        public override void WritePacket()
        {
            WriteShort(m_result.Count);

            foreach (var p in m_result)
            {
                WriteInt(p.WorldPosition.WorldId);
                WritePosition(p.WorldPosition.Position);
                WriteByte((byte)p.PlayerClass);
                WriteByte((byte)p.Gender);
                WriteByte(p.Level);
                WriteByte((byte)(p.InParty ? 3 : 0));//TODO 2 for loogin for group
                WriteString(p.Name, 56);
            }
        }
    }
}
