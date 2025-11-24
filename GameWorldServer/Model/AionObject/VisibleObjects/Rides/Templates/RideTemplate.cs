using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Rides.Templates
{
    public class RideTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("ride_type")]
        public byte RideType;//0,1,2
        [XmlElement("guild_color")]
        public bool GuildColor;
        [XmlElement("move_speed")]
        public float MoveSpeed;
        [XmlElement("fly_speed")]
        public float FlySpeed;
        [XmlElement("can_sprint")]
        public bool CanSprint;
        [XmlElement("sprint_speed")]
        public float SprintSpeed;
        [XmlElement("start_fp")]
        public short StartFp;
        [XmlElement("cost_fp")]
        public short CostFp;
        [XmlElement("erect")]
        public bool Erect;
        [XmlElement("bound_radius")]
        public BoundRadius BoundRadius;
        [XmlElement("altitude")]
        public float Altitude;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
        }
    }
}
