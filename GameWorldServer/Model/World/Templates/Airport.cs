using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    public class Airport : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("world")]
        public string World;
        [XmlElement("race")]
        public string m_race;
        [XmlIgnore]
        public Race Race;
        [XmlElement("location_alias")]
        public string LocationAlias;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
            World = Utility.Normalize(World);
            Race = m_race == "dark" ? Race.PcDark : m_race == "light" ? Race.PcLight : Race.All;
            LocationAlias = Utility.Normalize(LocationAlias);
        }
    }
}
