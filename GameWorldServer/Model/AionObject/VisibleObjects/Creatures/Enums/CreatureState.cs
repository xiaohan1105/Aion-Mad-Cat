using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums
{
    [Flags]
    public enum CreatureState : short
    {
        Active = 1,
        Flying = 1 << 1,
        Resting = 1 << 2,
        Sit_Chair = Resting,
        Sit_Ground = Resting,
        Dead = Active | Flying | Resting,
        FloatingCorpse = 1 << 3,
        FlyDead = Dead | FloatingCorpse,
        PrivateShop = Flying | FloatingCorpse,
        Looting = Resting | FloatingCorpse,
        Attack = 1 << 5,
        Walking = 1 << 6,
        NpcIdle = 1 << 6,//for npc
        Powershard = 1 << 7,
        Treatment = 1 << 8,
        Gliding = 1 << 9
    }
}
