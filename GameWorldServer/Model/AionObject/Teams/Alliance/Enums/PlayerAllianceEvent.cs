namespace GameWorldServer.Model.AionObject.Teams.Alliance.Enums
{
    public enum PlayerAllianceEvent
    {
        Leave = 0,
        LeaveTimeout = Leave,
        Banned = Leave,
        Movement = 1,
        Disconnected = 3,
        Join = 5,
        EnterOffline = 7,
        Unk = 9,
        Enter = 13,
        Reconnect = Enter,
        MemberPartyChange = Join,
        AppointViceCaptain = Enter,
        DemoteViceCaptain = Enter,
        AppointCaptain = Enter,
    }
}
