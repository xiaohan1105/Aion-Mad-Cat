using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Common
{
    public enum PlayerCharacterClass : byte
    {
        [XmlEnum("warrior")]
        Warrior = 0,
        /// <summary>
        /// Gladiator
        /// </summary>
        [XmlEnum("fighter")]
        Fighter = 1,
        /// <summary>
        /// Templar
        /// </summary>
        [XmlEnum("knight")]
        Knight = 2,
        [XmlEnum("scout")]
        Scout = 3,
        [XmlEnum("assassin")]
        Assassin = 4,
        [XmlEnum("ranger")]
        Ranger = 5,
        [XmlEnum("mage")]
        Mage = 6,
        /// <summary>
        /// Sorcerer
        /// </summary>
        [XmlEnum("wizard")]
        Wizard = 7,
        /// <summary>
        /// Spiritmaster
        /// </summary>
        [XmlEnum("elementalist")]
        Elementalist = 8,
        /// <summary>
        /// Priest
        /// </summary>
        [XmlEnum("cleric")]//Stupid NC
        Cleric = 9,
        /// <summary>
        /// Cleric
        /// </summary>
        [XmlEnum("priest")]//Stupid NC
        Priest = 10,
        [XmlEnum("chanter")]
        Chanter = 11,
        [XmlEnum("engineer")]
        Engineer = 12,
        [XmlEnum("rider")]
        Rider = 13,
        [XmlEnum("gunner")]
        Gunner = 14,
        [XmlEnum("artist")]
        Artist = 15,
        [XmlEnum("bard")]
        Bard = 16,
        [XmlEnum("all")]
        All,
        None = 0xFF,
    }

    public enum Race : byte
    {
        [XmlEnum("pc_light")]
        Elyos = 0,
        [XmlEnum("pc_dark")]
        Asmodians = 1,
        [XmlEnum("all")]
        All,
        Lycan,
        Construct,
        Carrier,
        Drakan,
        Lizardman,
        Teleporter,
        Naga,
        Brownie,
        Krall,
        Shulack,
        Barrier,
        CastleDoorElyos,
        CastleDoorAsmodians,
        CastleBoorDrakan,
        DeityElyos,
        DeityAsmodians,
        DeityDrakan,
        Outsider,
        Ratman,
        SemiHumanoid,
        Undead,
        Beast,
        MagicalMonster,
        Elemental,
        None,
        PlayableAny
    }

    [XmlType(AnonymousType = true)]
    public enum Gender : byte
    {
        [XmlEnum("male")]
        Male = 0,
        [XmlEnum("female")]
        Female,
        [XmlEnum("all")]
        All
    }
    public enum CharacterState : short
    {
        Active = 1,
        Flying = 1 << 1,
        FlightTeleport = 1 << 1,
        Resting = 1 << 2,
        Chair = 6,
        Dead = 7,
        FloatingCorpse = 1 << 3,
        PrivateShop = 10,
        Looting = 12,
        WeaponEquiped = 1 << 5,
        Walking = 1 << 6,
        NpcIdle = 1 << 6,
        Powershard = 1 << 7,
        Treatment = 1 << 8,
        Gliding = 1 << 9
    }
    public enum CharacterVisualState : byte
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
    public enum CharacterSeeState : byte
    {
        Normal = 0,
        Search1 = 1,
        Search2 = 2,
        Search5 = 5,
        Search10 = 10,
        Invisible = 128
    }
    public enum CharacterType : byte
    {
        Attackable = 0,
        Peace = 2,
        Aggressive = 8,
        Invulnerable = 10,
        Friend = 38,
        Support = 54
    }
    public enum CharacterCreateResponse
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
    public enum MoveMask : byte
    {
        Immediate = 0,
        Glide = 1 << 2,
        Fall = 1 << 3,
        Vehicle = 1 << 4,
        Mouse = 1 << 5,
        StartMove = 0xC0,
        StartMoveNew = 0xC4,
        NpcStartMove = 0xE0,
        NpcRunFast = 0xE2,
        NpcRunSlow = 0xE4,
        NpcWalkFast = 0xE8,
        NpcWalkSlow = 0xEA
    }
    public enum TeleportAnimation : byte
    {
        None = 0,
        Beam = 1,
        Jump = 3,
        NoneJump = 8
    }
    public enum EmotionType : byte
    {
        SelectTarget = 0,
        Jump = 1,
        Sit = 2,
        Stand = 3,
        Chair_Sit = 4,
        Chair_Up = 5,
        Airline_Start = 6,
        Airline_Stop = 7,
        Windstream_Start = 8,
        Windstream_Stop = 9,
        Windstream_Exit = 10,
        WindstreamBoost_Start = 11,
        WindstreamBoost_Stop = 12,
        Fly = 13,
        Land = 14,
        Ride = 15,
        Ride_End = 16,
        Death = 18,
        Resurrect = 19,
        SocialEmote = 21,
        Duel_End = 22,
        AttackMode = 24,
        RegularMode = 25,
        Walk = 26,
        Run = 27,
        OpenDoor = 31,
        CloseDoor = 32,//TODO ?
        PrivateShop_Start = 33,
        PrivateShop_Stop = 34,
        Emote_Start2 = 35,
        Powershard_Enable = 36,
        Powershard_Disable = 37,
        AttackMode2 = 38,
        RegularMode2 = 39,
        Loot_Start = 40,
        Loot_End = 41,
        QuestLoot_Start = 42,
        QuestLoot_End = 43,
        TurnBackRight = 44,
        TurnBackLeft = 45,
        Hit = 46,
        StopGlide = 47,
        StartGlide = 48,
        ToyPetFeed_Start = 50,
        ToyPetFeed_End = 51,
        Windstream_Srafe = 52,
        StartSprint = 53,
        EndSprint = 54,
        StartFlyBoostSpeed = 55,
        StopFlyBoostSpeed = 56,
        PetSnuggle = 114,
        PetEmotion2 = 121,
        PetEmotion3 = 122,
        PetEmotion4 = 123,
    }
}
