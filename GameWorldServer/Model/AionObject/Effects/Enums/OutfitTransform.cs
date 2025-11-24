using Common.Models.Enums;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Enums
{
    public enum OutfitTransform
    {
        None,
        SabageRoar,
        DefendRoar,
        WorldCrow,
        IdRunPolymorph01,
        IdRunPolymorph02,
        IdRunPolymorph03,
        IdRunPolymorph04,
        IdRunPolymorph05,
        IdRunPolymorph06,
        IdRunPolymorph07,
        IdRunPolymorph08,
        IdRunPolymorph09,
        IdRunPolymorph10
    }
    public static class OutfitTransformFunctions
    {
        public static uint GetWeaponId(this OutfitTransform outfitTransform, PlayerObject playerObject)
        {
            switch (outfitTransform)
            {
                case OutfitTransform.SabageRoar:
                    ///sword: 100002237
                    ///dagger: 100201861
                    ///bow: 101701681
                    switch (playerObject.Equipment.MainHandWeapon.Template.WeaponType)
                    {
                        case WeaponType.Dagger:
                            return 100201861;
                        case WeaponType.Sword:
                            return 100002237;
                        case  WeaponType.Bow:
                            return 101701681;
                    }
                    return 0;
                case OutfitTransform.DefendRoar:
                    ///sword: 100002230
                    ///dagger: 100201858
                    ///bow: 101701684
                    switch (playerObject.Equipment.MainHandWeapon.Template.WeaponType)
                    {
                        case WeaponType.Dagger:
                            return 100201858;
                        case WeaponType.Sword:
                            return 100002230;
                        case WeaponType.Bow:
                            return 101701684;
                    }
                    return 0;
                default:
                    return 0;
            }
        }
        public static uint GetOutfitId(this OutfitTransform outfitTransform, ACreatureObject creature)
        {
            switch (outfitTransform)
            {
                case OutfitTransform.SabageRoar:
                    ///men: 110000065
                    ///women: 110000066
                    return (uint)(creature is PlayerObject ? ((PlayerObject)creature).Gender == Gender.Male ? 110000065 : 110000066 : 0);
                case OutfitTransform.DefendRoar:
                    ///men: 110000067
                    ///women: 110000068
                    return (uint)(creature is PlayerObject ? ((PlayerObject)creature).Gender == Gender.Male ? 110000067 : 110000068 : 0);
                case OutfitTransform.WorldCrow:
                    return 110901697;
                case OutfitTransform.IdRunPolymorph01:
                    return 110901698;
                case OutfitTransform.IdRunPolymorph02:
                    return 110901699;
                case OutfitTransform.IdRunPolymorph03:
                    return 110901700;
                case OutfitTransform.IdRunPolymorph04:
                    return 110901701;
                case OutfitTransform.IdRunPolymorph05:
                    return 110901702;
                case OutfitTransform.IdRunPolymorph06:
                    return 110901703;
                case OutfitTransform.IdRunPolymorph07:
                    return 110901704;
                case OutfitTransform.IdRunPolymorph08:
                    return 110901705;
                case OutfitTransform.IdRunPolymorph09:
                    return 110901706;
                case OutfitTransform.IdRunPolymorph10:
                    return 110901707;
                default:
                    return 0;
            }
        }
    }
}
