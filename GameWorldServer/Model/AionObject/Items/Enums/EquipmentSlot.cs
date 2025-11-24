using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Enums
{
    [Flags]
    public enum EquipmentSlot : long
    {
        [XmlEnum("none")]
        None = 0,
        [XmlEnum("main")]
        MainHand = 1,
        [XmlEnum("sub")]
        SubHand = 1L << 1,
        [XmlEnum("main_or_sub")]
        EitherHand = MainHand | SubHand,
        [XmlEnum("head")]
        Head = 1 << 2,
        [XmlEnum("torso")]
        Torso = 1 << 3,
        [XmlEnum("glove")]
        Hands = 1 << 4,
        [XmlEnum("foot")]
        Foot = 1 << 5,
        EarLeft = 1 << 6,
        EarRight = 1 << 7,
        FingerLeft = 1 << 8,
        FingerRight = 1 << 9,
        [XmlEnum("right_or_left_ear")]
        EitherEar = EarLeft | EarRight,
        [XmlEnum("right_or_left_finger")]
        EitherFinger = FingerLeft | FingerRight,
        [XmlEnum("neck")]
        Neck = 1 << 10,
        [XmlEnum("shoulder")]
        Shoulders = 1 << 11,
        [XmlEnum("leg")]
        Legs = 1 << 12,
        [XmlEnum("left_battery")]
        BatteryLeft = 1 << 13,
        [XmlEnum("right_battery")]
        BatteryRight = 1 << 14,
        [XmlEnum("right_or_left_battery")]
        EitherBattery = BatteryLeft | BatteryRight,
        [XmlEnum("wing")]
        Wings = 1 << 15,
        [XmlEnum("waist")]
        Waist = 1 << 16,
        OffMainHand = 1 << 17,
        OffSubHand = 1 << 18,
        [XmlEnum("t_shirt")]
        Plume = 1 << 19,
        [XmlEnum("bracelet")]
        Bracelet = 1 << 21,
        [XmlEnum("badge")]
        Badge = 1 << 23,
        EitherOffHand = OffMainHand | OffSubHand,
        Armors = Torso | Hands | Foot | Shoulders | Legs | Head,
        ArmorsWithoutHelmet = Torso | Hands | Foot | Shoulders | Legs,
        Weapon = EitherHand | EitherOffHand,
        Accessory = Waist | Neck | EitherEar | EitherFinger | Plume | Bracelet,

        Stigma1 = 1L << 30,
        Stigma2 = 1L << 31,
        Stigma3 = 1L << 32,
        Stigma4 = 1L << 33,
        Stigma5 = 1L << 34,
        Stigma6 = 1L << 35,
        Stigma7 = 1L << 36,

        Stigmas = Stigma1 | Stigma2 | Stigma3 | Stigma4 | Stigma5 | Stigma6 | Stigma7,

        Estima1 = 1L << 40,
        Estima2 = 1L << 41,
        Estima3 = 1L << 42,
        Estima4 = 1L << 43,
        Estima5 = 1L << 44,
        Estima6 = 1L << 45,

        Estimas = Estima1 | Estima2 | Estima3 | Estima4 | Estima5 | Estima6
    }

    public static class EquipmentSlotFunctions
    {
        public static bool IsWeaponSlot(this EquipmentSlot slot) => EquipmentSlot.Weapon.HasFlag(slot);
        public static bool IsAccessorySlot(this EquipmentSlot slot) => EquipmentSlot.Accessory.HasFlag(slot);
        public static bool IsSymmetricSlot(this EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.EitherHand:
                case EquipmentSlot.EitherEar:
                case EquipmentSlot.EitherFinger:
                case EquipmentSlot.EitherBattery:
                case EquipmentSlot.EitherOffHand:
                    return true;
                default:
                    return false;
            }
        }
        public static bool IsSymmetricPartSlot(this EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.MainHand:
                case EquipmentSlot.SubHand:
                case EquipmentSlot.OffMainHand:
                case EquipmentSlot.OffSubHand:
                case EquipmentSlot.EarLeft:
                case EquipmentSlot.EarRight:
                case EquipmentSlot.FingerLeft:
                case EquipmentSlot.FingerRight:
                    return true;
                default:
                    return false;
            }
        }
        public static bool IsStigma(this EquipmentSlot slot) => EquipmentSlot.Stigmas.HasFlag(slot);
        public static bool IsEstima(this EquipmentSlot slot) => EquipmentSlot.Estimas.HasFlag(slot);
        public static EquipmentSlot GetSymmetricSlot(this EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.MainHand:
                case EquipmentSlot.SubHand:
                    return EquipmentSlot.EitherHand;
                case EquipmentSlot.OffMainHand:
                case EquipmentSlot.OffSubHand:
                    return EquipmentSlot.EitherOffHand;
                case EquipmentSlot.EarLeft:
                case EquipmentSlot.EarRight:
                    return EquipmentSlot.EitherEar;
                case EquipmentSlot.FingerLeft:
                case EquipmentSlot.FingerRight:
                    return EquipmentSlot.EitherFinger;
                default:
                    return slot;
            }
        }
        public static EquipmentSlot[] GetSymmetricPartSlots(this EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.EitherEar:
                    return new EquipmentSlot[] { EquipmentSlot.EarLeft, EquipmentSlot.EarRight };
                case EquipmentSlot.EitherFinger:
                    return new EquipmentSlot[] { EquipmentSlot.FingerLeft, EquipmentSlot.FingerRight };
                case EquipmentSlot.EitherHand:
                    return new EquipmentSlot[] { EquipmentSlot.MainHand, EquipmentSlot.SubHand };
                case EquipmentSlot.EitherOffHand:
                    return new EquipmentSlot[] { EquipmentSlot.OffMainHand, EquipmentSlot.OffSubHand };
                default:
                    return new EquipmentSlot[] { slot };
            }
        }
    }
}
