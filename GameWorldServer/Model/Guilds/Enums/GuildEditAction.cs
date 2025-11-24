namespace GameWorldServer.Model.Guilds.Enums
{
    public enum GuildEditAction : byte
    {
        ChangeLevel = 0,
        ChangeRank = 1,
        ChangePermissions = 2,
        ChangePoints = 3, 
        ChangeKinah = 4,
        ChangeAnnouncement = 5,
        Disband = 6,
        Recover = 7,
        UpdateAnnoincement = 8,
        Unk = 0x10,
        ChangeDescription = 0x0C,
        ChangeJoinType = 0x0D,
        ChangeMinLvl = 0x0E

    }
}
