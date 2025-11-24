using AuthenticationServer.Services;
using Common.Network.Packets.Aion;
using Common.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace AuthenticationServer.Network.Aion.Server
{
    public class SP_RealmList : ServerPacket
    {
        public override void WritePacket()
        {
            WriteByte((byte)RealmService.Instance.RealmTable.Realms.Count); // Size of list
            WriteByte(1); // Last Server (if -1, player gets the dialog "Would you like to connect to the recommended server XXX?")

            byte MaxRealmID = 0;
            foreach (RealmInformations realm in RealmService.Instance.RealmTable.Realms)
            {
                if (realm.ID > MaxRealmID)
                    MaxRealmID = realm.ID;
                WriteByte(realm.ID);                                                // Server ID
                WriteBytes(Utility.IPAddressToByteArray(realm.Address));            // Server IP
                WriteInt(realm.ConnectingPort);                                               // Server Port
                WriteByte(realm.AgeLimit);                                                      // Age Limit
                WriteByte((byte)realm.ServerType);                                                       // Server Type (0 = PvE, 1 = PvP)
                WriteShort(realm.CurrentPlayers);                                                      // TODO Current Players
                WriteShort(realm.MaxPlayers);                                       // TODO Max Players
                WriteBool(realm.Online);                                                       // Server Status (0 = Down, 1 = Up)
                WriteInt(1);                                                        // Server Bits
                WriteByte(1);                                                       // Server Brackets
            }

            WriteShort((short)(MaxRealmID + 1)); // MaxID + 1
            WriteBool(false); // Autoconnect 0 = Off, 1 = On

            for (int i = 1; i < MaxRealmID; i++)
            {
                WriteByte(0); // Character Count
            }

        }
    }
}
