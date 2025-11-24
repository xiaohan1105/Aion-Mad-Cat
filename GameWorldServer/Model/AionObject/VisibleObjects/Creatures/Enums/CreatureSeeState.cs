using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums
{
    [Flags]
    public enum CreatureSeeState : byte
    {
        Normal = 0,
        Search1 = 1,
        Search2 = 2,
        Search5 = 5,
        Search10 = 10,
        Invisible = 128
    }
}
