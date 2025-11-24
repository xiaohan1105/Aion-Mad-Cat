using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.Quests.Enums;
using GameWorldServer.Model.World.Templates;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Airlines : ServerPacket
    {
        NpcObject m_npc;
        Airline m_airline;

        public SP_Airlines(NpcObject npc, Airline airline)
        {
            m_npc = npc;
            m_airline = airline;
        }

        public override void WritePacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            HashSet<AirlineTranspor> disabledAirlines = m_airline.GetDisableAirline(player);
            WriteUInt(m_npc.ObjectId);
            WriteShort((short)m_airline.Id);
            WriteShort(disabledAirlines.Count);
            foreach (var airline in disabledAirlines)
            {
                WriteInt((int)airline.Airport.Id);
            }
        }
    }
}
