using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums
{
    [Flags]
    public enum CreatureVisualState : byte
    {
        Visible = 0,
        Hide1 = 1,
        Hide2 = 2,
        Hide3 = 3,
        Hide5 = 5,
        Hide10 = 10,
        Hide13 = 13,
        Hide20 = 20,
        Blinking = 64,
        Invisible = 128
    }
}
