namespace GameWorldServer.Model.AionObject.Teams.Party.Enums
{
    public enum PlayerPartyEvent : byte
    {
        Leave = 0,
        Movement = 1,
        Disconnected = 3,
        Join = 5,
        EnterOffline = 7,
        Enter = 13,
        Update = Enter,
        Unk = 9
    }
}
