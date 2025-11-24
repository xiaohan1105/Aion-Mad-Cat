using System;

namespace GameWorldServer.Model.Skills.Enums
{
    [Flags]
    public enum AbnormalState
    {
        Buff = 0,
        Poison = 1,
        Bleed = 1 << 1,
        Paralyze = 1 << 2,
        Sleep = 1 << 3,
        Root = 1 << 4,
        Blind = 1 << 5,
        Confuse = 1 << 6,//?? test
        Disease = 1 << 7,
        Silence = 1 << 8,
        Fear = 1 << 9,
        Curse = 1 << 10,
        Chaos = 1 << 11,
        Stun = 1 << 12,
        Petrification = 1 << 13,
        Stumble = 1 << 14,
        Stagger = 1 << 15,
        OpenAerial = 1 << 16,
        Snare = 1 << 17,
        Slow = 1 << 18,
        Spin = 1 << 19,
        Bind = 1 << 20,
        Deform = 1 << 21,
        CannotMove = 1 << 22,
        CannotFly = 1 << 23,
        Knockback = 1 << 24,
        UnkStun = 1 << 25,
        StunLike = 1 << 26,//TODO
        Flying = 1 << 27,
        Nflying = 1 << 28,
        Invisible = 1 << 29,
        None,
        MentalGroup = Paralyze | Stun,
        PhysicalGroup = Stumble | OpenAerial | Stagger | Spin | CannotMove,
        DismoutRide = Spin | Root | Sleep | Stumble | Stun | Stagger | OpenAerial | Paralyze | Petrification | CannotMove | CannotFly | Fear | Snare
    }
}
