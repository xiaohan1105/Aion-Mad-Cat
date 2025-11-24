using GameWorldServer.Model.Stats.Enums;
using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model
{
    public enum AccountPassKeyResponse : byte
    {
        NewKey = 0,
        EditKey = 2,
        InputKey = 3
    }
    public enum AccountPassKeyType : byte
    {
        NewKeyDialog = 0,
        InputKeyDialog = 1,
        MessageDialog = 2
    }
    public enum MagicalElement
    {
        None,
        Fire,
        Water,
        Air,
        Earth,
        Light,
        Dark
    }
    public static class MagicalElementFunctions
    {
        public static StatType GetResistStat(this MagicalElement element)
        {
            switch (element)
            {
                case MagicalElement.Fire:
                    return StatType.EdFire;
                case MagicalElement.Water:
                    return StatType.EdWater;
                case MagicalElement.Air:
                    return StatType.EdAir;
                case MagicalElement.Earth:
                    return StatType.EdEarth;
                case MagicalElement.Light:
                    return StatType.EdLight;
                case MagicalElement.Dark:
                    return StatType.EdDark;
                default:
                    return StatType.None;
            }
        }
    }
    [Flags]
    [XmlType(AnonymousType = true)]
    public enum AttackType
    {
        [XmlEnum("physical")]
        Physical = 1,
        [XmlEnum("magical")]
        Magical = 1 << 1,
        [XmlEnum("magical_fire")]
        MagicalFire = Magical | 1 << 2,
        [XmlEnum("magical_water")]
        MagicalWater = Magical | 1 << 3,
        [XmlEnum("magical_earth")]
        MagicalEarth = Magical | 1 << 4,
        [XmlEnum("magical_wind")]
        MagicalWind = Magical | 1 << 5
    }
    public static class AttackTypeFunctions
    {
        public static MagicalElement GetElement(this AttackType type)
        {
            switch (type)
            {
                case AttackType.MagicalFire:
                    return MagicalElement.Fire;
                case AttackType.MagicalWater:
                    return MagicalElement.Water;
                case AttackType.MagicalEarth:
                    return MagicalElement.Earth;
                case AttackType.MagicalWind:
                    return MagicalElement.Air;
                default:
                    return MagicalElement.None;
            }
        }
    }

    [XmlType(AnonymousType = true)]
    public enum XmlBoolean : byte
    {
        [XmlEnum("FALSE")]
        FALSE = 0,
        [XmlEnum("TRUE")]
        TRUE = 1
    }

    [XmlType(AnonymousType = true)]
    public enum StigmaType
    {
        [XmlEnum("Enhanced1")]
        Enhanced1,
        [XmlEnum("Enhanced2")]
        Enhanced2
    }

    [XmlType(AnonymousType = true)]
    public enum SubEnchantMaterialEffectType
    {
        Probability = 0,
        [XmlEnum("cash_option_prob")]
        CashOptionProbability
    }

    public enum StorageDisplayType
    {
        None = 1,
        Drop = 17,
        NewItem = 25
    }

    public enum MovementType : byte
    {
        ElevatorJump = 208,
        ElevatorMove = 240,
        ElevatorStand = 24,
        ElevatorOn = 16,
        GlideDown = 196,
        GlideMoveStart = 228,
        GlideMove = 164,
        GlideUp = 132,
        StartKeyboard = 192,
        StartMouse = 224,
        Stop = 0,
        ValidationElevator = 144,
        ValidationJump = 8,
        ValidationJumpInMove = 72,
        ValidationKeyboard = 128,
        ValidationMouse = 160,
    }

    public enum PublicMessageType
    {
        Regular = 0,
        Shout = 3,
        Whisper = 4,
        Group = 5,
        Alliance = 6,
        GroupLeader = 7,
        Legion = 10,
        SystemYellow = 0x19,
        SystemWhite = 0x20,
        SystemAlert = 0x22
    }

    public enum ItemError : byte
    {
        None = 0,
        NoSpaceLeft,
    }

    public enum ChatType : byte
    {
        Normal = 0,
        Shout = 3,
        Whisper = 4,
        Group = 5,
        Alliance = 6,
        GroupLeader = 7,
        League = 8,
        LeagueLeader = 9,
        Legion = 10,
        Command = 24,
        System = 26,
        Yellow = 36
    }
}
