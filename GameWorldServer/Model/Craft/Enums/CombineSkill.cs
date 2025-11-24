using System.Xml.Serialization;

namespace GameWorldServer.Model.Craft.Enums
{
    public enum CombineSkill
    {
        None,
        [XmlEnum("gathering_a")]
        Gathering_a,
        [XmlEnum("gathering_b")]
        Gathering_b,
        [XmlEnum("aerial_gathering")]
        AerialGathering,
        [XmlEnum("cooking")]
        Cooking,
        [XmlEnum("weaponsmith")]
        Weaponsmith,
        [XmlEnum("armorsmith")]
        Armorsmith,
        [XmlEnum("tailoring")]
        Tailoring,
        [XmlEnum("leatherwork")]
        Leatherwork,
        [XmlEnum("carpentry")]
        Carpentry,
        [XmlEnum("alchemy")]
        Alchemy,
        [XmlEnum("handiwork")]
        Handiwork,
        [XmlEnum("convert")]
        Convert,
        [XmlEnum("menuisier")]
        Menuisier,
        [XmlEnum("highcraft")]
        Highcraft,
        [XmlEnum("highreform")]
        Highreform
    }
    public static class CombineSkillFunctions
    {
        public static bool IsAutoLearn(this CombineSkill combineSkill)
        {
            switch (combineSkill)
            {
                case CombineSkill.Gathering_a:
                case CombineSkill.Gathering_b:
                case CombineSkill.AerialGathering:
                case CombineSkill.Convert:
                case CombineSkill.Highcraft:
                case CombineSkill.Highreform:
                    return true;
                default:
                    return false;
            }
        }
        public static byte GetMinLevel(this CombineSkill combineSkill)
        {
            switch (combineSkill)
            {
                case CombineSkill.Gathering_b:
                case CombineSkill.AerialGathering:
                case CombineSkill.Convert:
                    return 10;
                case CombineSkill.Highcraft:
                case CombineSkill.Highreform:
                    return 66;
                default:
                    return 1;
            }
        }
        public static byte GetMaxLevel(this CombineSkill combineSkill)
        {
            switch (combineSkill)
            {
                case CombineSkill.Gathering_a:
                    return 9;
                default:
                    return byte.MaxValue;
            }
        }
        public static CombineSkill GetTransform(this CombineSkill combineSkill)
        {
            switch (combineSkill)
            {
                case CombineSkill.Gathering_a:
                    return CombineSkill.Gathering_b;
                default:
                    return CombineSkill.None;
            }
        }
        public static ushort GetSkillId(this CombineSkill combineSkill)
        {
            switch (combineSkill)
            {
                case CombineSkill.Gathering_a:
                    return 30001;
                case CombineSkill.Gathering_b:
                    return 30002;
                case CombineSkill.AerialGathering:
                    return 30003;
                case CombineSkill.Cooking:
                    return 40001;
                case CombineSkill.Weaponsmith:
                    return 40002;
                case CombineSkill.Armorsmith:
                    return 40003;
                case CombineSkill.Tailoring:
                    return 40004;
                case CombineSkill.Leatherwork:
                    return 40005;
                case CombineSkill.Carpentry:
                    return 40006;
                case CombineSkill.Alchemy:
                    return 40007;
                case CombineSkill.Handiwork:
                    return 40008;
                case CombineSkill.Convert:
                    return 40009;
                case CombineSkill.Menuisier:
                    return 40010;
                case CombineSkill.Highcraft:
                    return 40011;
                case CombineSkill.Highreform:
                    return 40012;
                default:
                    return 0;
            }
        }
    }
}
