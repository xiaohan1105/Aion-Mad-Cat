using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using MathCore;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    public class Hotspot : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("world")]
        public string World;
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
        [XmlElement("z")]
        public float Z;
        [XmlIgnore]
        public Vector3F Position;
        [XmlElement("dir")]
        public short Dir;
        [XmlElement("race")]
        public string m_race;
        [XmlIgnore]
        public Race Race;
        [XmlElement("required_base_gold")]
        public int RequiredBaseGold;
        [XmlElement("required_distance_gold")]
        public float RequiredDistanceGold;
        [XmlElement("recommend_level")]
        public byte RecommendLevel;

        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            World = Utility.Normalize(World);
            m_race = Utility.Normalize(m_race);
            Position = new Vector3F(X, Y, Z);
            if (m_race == "dark") Race = Race.PcDark;
            else Race = Race.PcLight;
        }
    }
}
