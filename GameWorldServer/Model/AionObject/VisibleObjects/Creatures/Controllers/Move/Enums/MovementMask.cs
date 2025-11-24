using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums
{
    [Flags]
    public enum MovementMask
    {
        None = -1,
        Immediate = 0,
        Glide = 0x04,
        Fall = 0x08,
        Vehicle = 0x10,
        Mouse = 0x20,
        StartMove = 0xC0,
        StartMoveNew = 0xC4,
        NpcStartMove = 0xE0,
        NpcRunFast = 0xE2,
        NpcRunSlow = 0xE4,
        NpcWalkFast = 0xE8,
        NpcWalkSlow = 0xEA
    }
}
