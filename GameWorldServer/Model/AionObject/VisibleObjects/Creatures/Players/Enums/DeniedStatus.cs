using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums
{
    [Flags]
    public enum DeniedStatus : short
    {
        VieweDetails = 1,
        Trade = 2,
        InviteTeam = 4,
        InviteGuild = 8,
        Friend = 16,
        Dule = 32
    }
}
