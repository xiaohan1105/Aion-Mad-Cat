using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums
{
    [Flags]
    public enum ReviveState : byte
    {
        Flying,
        Prison,
        PvP
    }
}
