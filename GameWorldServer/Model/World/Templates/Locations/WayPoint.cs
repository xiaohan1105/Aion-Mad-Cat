using AiCore.Enums;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Locations
{
    public class WayPoint : Point3
    {
        [XmlElement("stay_duration")]
        public int StayDuration;
        [XmlElement("stay_motion")]
        public NpcAiIdleMotionType stay_motion;//TODO
        [XmlElement("move_next_motion")]
        public NpcAiMoveNextMotionType MoveNextMotionType;
        [XmlElement("depature_msg")]
        public string DepatureMsg;
        [XmlIgnore]
        public ClientStringTemplate DepatureDescription;
        [XmlElement("depature_motion")]
        public NpcAiMotionType DepatureMotion;
        [XmlElement("arrival_motion")]
        public NpcAiMotionType ArrivalMotion;

        [XmlElement("yaw")]
        public float Yaw;//TODO
        [XmlElement("pitch")]
        public float Pitch;//TODO
        [XmlElement("roll")]
        public float Roll;//TODO

        [XmlElement("dragon_spawn_name")]
        public string DragonSpawnName;
        [XmlIgnore]
        public short Index;

        public override void PostDeserialize()
        {
            base.PostDeserialize();
            DepatureDescription = DataManager.Instance.Strings[DepatureMsg];
        }
    }
}
