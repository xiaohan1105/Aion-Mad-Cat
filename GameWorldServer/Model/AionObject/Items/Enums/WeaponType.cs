using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Enums
{
    [XmlType(AnonymousType = true)]
    public enum WeaponType
    {
        [XmlEnum("1h_dagger")]
        Dagger,
        [XmlEnum("1h_mace")]
        Mace,
        [XmlEnum("1h_sword")]
        Sword,
        [XmlEnum("1h_toolhoe")]
        Toolhoe,
        [XmlEnum("2h_book")]
        Book,
        [XmlEnum("2h_orb")]
        Orb,
        [XmlEnum("2h_polearm")]
        Polearm,
        [XmlEnum("2h_staff")]
        Staff,
        [XmlEnum("2h_sword")]
        Sword2H,
        [XmlEnum("2h_toolpick")]
        Toolpick,
        [XmlEnum("2h_toolrod")]
        Toolrod,
        [XmlEnum("bow")]
        Bow,
        [XmlEnum("1h_gun")]
        Revorver,
        [XmlEnum("2h_cannon")]
        Cannon,
        [XmlEnum("2h_harp")]
        Harp,
        [XmlEnum("2h_keyblade")]
        KeyBlade,
        [XmlEnum("dh_sword")]
        DhSword,
        [XmlEnum("dh_gauntlet")]
        DhGauntlet,
        [XmlEnum("2h_wand")]
        Wand,
        [XmlEnum("2h_spray")]
        Spray,
        [XmlEnum("dh_magichand")]
        DhMagichand,
        [XmlEnum("noweapon")]
        NoWeapon,
        [XmlEnum("allwp")]
        AllWp
    }

    public static class WeaponTypeFunctions
    {
        public static bool PossibleDual(this WeaponType weaponType)
        {
            switch (weaponType)
            {
                case WeaponType.Dagger:
                case WeaponType.Sword:
                case WeaponType.Revorver:
                case WeaponType.Wand:
                    return true;
                default:
                    return false;
            }
        }
        public static bool IsMagical(this WeaponType weaponType)
        {
            switch (weaponType)
            {
                case WeaponType.Book:
                case WeaponType.Orb:
                case WeaponType.Revorver:
                case WeaponType.Cannon:
                case WeaponType.Harp:
                case WeaponType.KeyBlade:
                    return true;
                default:
                    return false;
            }
        }
    }

}
