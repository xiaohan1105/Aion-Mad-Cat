namespace GameWorldServer.Model.Friends.Enums
{
    public enum FriendSystemMessage : byte
    {
        Added = 0,
        IsOffline = 1,
        AlreadyFriend = 2,
        NotFound = 3,
        Denied = 4,
        ListFull = 5,
        Removed = 6,
        Blocked = 7,
        Dead = 8,
        Note = 0x21
    }
}
