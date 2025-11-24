using System.Xml.Serialization;

namespace AiCore.Enums
{
    public enum NpcAiMotionType
    {
        [XmlEnum("(No motion)")]
        NoMotion,
        [XmlEnum("liftbox")]
        Liftbox,
        [XmlEnum("dropbox")]
        Dropbox,
        [XmlEnum("knee")]
        Knee,
        [XmlEnum("point")]
        Point,
        [XmlEnum("Once_motion_5")]
        OnceMotion_5,
        [XmlEnum("nwork")]
        Nwork
    }
}
