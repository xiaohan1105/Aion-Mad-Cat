using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Database;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.Broker.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayersList : ServerPacket
    {
        bool m_emptyList;

        public SP_PlayersList(bool emptyList)
        {
            m_emptyList = emptyList;
        }

        public override void WritePacket()
        {
            WriteByte(m_emptyList ? (byte)0 : (byte)2);
            WriteInt(Connection.Account.Id);
            if (m_emptyList)
            {
                WriteByte(0);
            }
            else
            {
                PlayerService.LoadPlayersTo(Connection.Account);

                List<PlayerTemplate> players = Connection.AionConnection().PlayerCharacters;

                DeletePlayerCharacters(ref players);

                WriteByte((byte)players.Count);//Character Count

                foreach (var player in players)
                {
                    PlayerPacket.WritePlayerTemplate(this, player);

                    Skip(40);

                    Skip(52);

                    WriteInt(player.DeletetionTime == null ? 0 : ((DateTime)player.DeletetionTime).ToUnixSec());//Delete Time
                    WriteShort(player.ClientSetting.Display);//Show Helmet
                    WriteShort(0);
                    WriteInt(player.Mails.LetterCount);// All Mail Count
                    WriteInt(player.Mails.UnreadCount);// Unread Mail Count
                    WriteInt(0);
                    WriteInt(0);
                    WriteInt(0);
                    WriteLong(BrokerService.Instance.GetTotalSelledKinah(player.Id));// Collected money from broker
                    Skip(150);
                }
            }
        }
        void DeletePlayerCharacters(ref List<PlayerTemplate> players)
        {
            List<PlayerTemplate> deletingPlayers = players.Where(c => c.DeletetionTime != DateTime.MinValue && c.DeletetionTime <= DateTime.Now).ToList();

            foreach (var deletingCharacter in deletingPlayers)
            {
                players.Remove(deletingCharacter);
                GameDbCollection.Instance.Players.RemoveObject(deletingCharacter.DBPlayer);
                GameIdFactory.Instance.FreeId(GameIdStorageType.Players, (int)deletingCharacter.DBPlayer.Id);
            }
        }
    }
}
