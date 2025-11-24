using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SearchPlayer : ClientPacket
    {
        string m_name;
        int m_worldId;
        PlayerClass m_classMask;
        byte m_minLvl, m_maxLvl;
        bool m_lfg;
        public override void ReadProcessPacket()
        {
            m_name = ReadString(52);
            m_worldId = ReadInt();
            m_classMask = (PlayerClass)ReadInt();
            m_minLvl = ReadByte();
            m_maxLvl = ReadByte();
            m_lfg = ReadBool();
            ReadByte();//unk 0x00 in search pane 0x30 in /who?
        }

        public override void RunProcessPacket()
        {
            ICollection<PlayerObject> result = PlayerService.SearchPlayer(m_name, m_worldId, m_classMask, m_minLvl, m_maxLvl, m_lfg);
            Connection.AionConnection().Player.PlayerController.OnSearchPlayers(result);
        }
    }
}
