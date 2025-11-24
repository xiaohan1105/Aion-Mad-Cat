using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    public class ClientSetting
    {
        #region variables
        protected DBClientSetting m_dBClientSetting;
        #endregion
        #region Properties
        public DBClientSetting DBClientSetting => m_dBClientSetting;
        public uint PlayerId => m_dBClientSetting.PlayerId;
        public byte[] UiSetting { get => m_dBClientSetting.UiSetting; set => m_dBClientSetting.UiSetting = value; }
        public byte[] Shortcuts { get => m_dBClientSetting.Shortcuts; set => m_dBClientSetting.Shortcuts = value; }
        public byte[] HouseBuddies { get => m_dBClientSetting.HouseBuddies; set => m_dBClientSetting.HouseBuddies = value; }
        public DeniedStatus Deny { get => m_dBClientSetting.Deny; set => m_dBClientSetting.Deny = value; }
        public short Display { get => m_dBClientSetting.Display; set => m_dBClientSetting.Display = value; }
        #endregion
        public ClientSetting(DBClientSetting dBClientSetting)
        {
            m_dBClientSetting = dBClientSetting;
        }

        public ClientSetting(uint playerId)
        {
            m_dBClientSetting = new DBClientSetting(playerId);
        }
    }
}
