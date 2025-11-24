using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities.Patterns;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace AuthenticationServer.Services
{
    [XmlType(AnonymousType = true)]
    public class RealmInformations
    {
        [XmlAttribute(AttributeName = "ID")]
        public byte ID;
        [XmlAttribute(AttributeName = "IP")]
        public string Address;
        [XmlAttribute(AttributeName = "ConnectingPort")]
        public short ConnectingPort;
        [XmlAttribute(AttributeName = "MaxPlayers")]
        public short MaxPlayers;
        [XmlAttribute(AttributeName = "Password")]
        public string Password;
        [XmlAttribute(AttributeName = "AgeLimit")]
        public byte AgeLimit;
        [XmlAttribute(AttributeName = "ServerType")]
        public ServerType ServerType;
        [XmlIgnore]
        public bool Online = false;
        [XmlIgnore]
        public short CurrentPlayers = 0;
    }

    [XmlRoot(ElementName = "WorldServers")]
    public class RealmTable
    {
        [XmlAttribute(AttributeName = "Port")]
        public short Port;
        [XmlElement(ElementName = "WorldServer")]
        public List<RealmInformations> Realms;
    }

    public enum ServerType : byte
    {
        PvE = 0,
        PvP = 1
    }
    [Startup(StartupType.Ninth)]
    public class RealmService : Singleton<RealmService>, IStartup
    {
        public RealmTable RealmTable;

        public void Initialize()
        {
            XmlSerializer ser = new XmlSerializer(typeof(RealmTable));
            using (StreamReader rdr = new StreamReader("WorldServers.xml"))
            {
                RealmTable = (RealmTable)ser.Deserialize(rdr);
            }
        }
        public bool IsValid(byte serverId, string password)
        {
            foreach (var Realm in RealmTable.Realms)
            {
                if (Realm.ID == serverId && Realm.Password == password)
                {
                    return true;
                }
            }
            return false;
        }
        public void SetServerStatus(byte serverId, bool online)
        {
            if (serverId != 0)
                RealmTable.Realms.Where(r => r.ID == serverId).Single().Online = online;
        }
        public void AddAccount(int serverId, int accountId)
        {
            if (serverId != 0)
                RealmTable.Realms.Where(r => r.ID == serverId).Single().CurrentPlayers++;
        }
        public void RemoveAccount(int serverId, int accountId)
        {
            if (serverId != 0)
                RealmTable.Realms.Where(r => r.ID == serverId).Single().CurrentPlayers--;
        }
    }
}
