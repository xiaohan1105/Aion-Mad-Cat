using System.Xml.Serialization;

namespace AiCore.Enums
{
    public enum NpcAiMoveNextMotionType
    {
        [XmlEnum("(Default motion)")]
        DefaultMotion,
        [XmlEnum("(Default nwalk motion)")]
        DefaultNwalkMotion,
        [XmlEnum("walkbox")]
        Walkbox,
        [XmlEnum("Extended_nwalk_motion_2")]
        ExtendedNwalkMotion_2,
        [XmlEnum("Extended_nwalk_motion_3")]
        ExtendedNwalkMotion_3,
        [XmlEnum("Extended_nwalk_motion_4")]
        ExtendedNwalkMotion_4,
        [XmlEnum("Extended_nwalk_motion_5")]
        ExtendedNwalkMotion_5,
        [XmlEnum("(Default nrun motion)")]
        DefaultNrunMotion,
        [XmlEnum("Extended_nrun_motion_1")]
        ExtendedNrunMotion_1,
        [XmlEnum("Extended_nrun_motion_2")]
        ExtendedNrunMotion_2,
        [XmlEnum("Extended_nrun_motion_3")]
        ExtendedNrunMotion_3,
        [XmlEnum("Extended_nrun_motion_4")]
        ExtendedNrunMotion_4,
        [XmlEnum("Extended_nrun_motion_5")]
        ExtendedNrunMotion_5,
        [XmlEnum("(Default crun motion)")]
        DefaultCrunMotion,
        [XmlEnum("Extended_crun_motion_1")]
        ExtendedCrunMotion_1,
        [XmlEnum("Extended_crun_motion_2")]
        ExtendedCrunMotion_2,
        [XmlEnum("Extended_crun_motion_3")]
        ExtendedCrunMotion_3,
        [XmlEnum("Extended_crun_motion_4")]
        ExtendedCrunMotion_4,
        [XmlEnum("Extended_crun_motion_5")]
        ExtendedCrunMotion_5
    }
}
