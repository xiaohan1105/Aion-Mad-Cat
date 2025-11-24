namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums
{
    public enum PlayerCreateResponse
    {
        Success = 0,
        Failed = 1,
        DatabaseError = 2,
        LimitExceeded = 4,
        InvalidName = 5,
        ForbiddenWords = 9,
        NameAlreadyUsed = 10,
        NameReserved = 11,
        WrongRace = 12,
        CharacterCreate = 22
    }
}
