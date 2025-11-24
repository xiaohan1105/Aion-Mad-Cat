using System.Xml.Serialization;

namespace AiCore.Enums
{
    public enum NpcAiIdleMotionType
    {
        [XmlEnum("(Default idle motion)")]
        DefaultIdleMotion,
        [XmlEnum("idlebox")]
        Idlebox,
        [XmlEnum("Extended_idle_motion_2")]
        Extended_Idle_Motion_2,
        [XmlEnum("Extended_idle_motion_3")]
        Extended_Idle_Motion_3,
        [XmlEnum("Extended_idle_motion_4")]
        Extended_Idle_Motion_4,
        [XmlEnum("Extended_idle_motion_5")]
        Extended_Idle_Motion_5,
    }
}
