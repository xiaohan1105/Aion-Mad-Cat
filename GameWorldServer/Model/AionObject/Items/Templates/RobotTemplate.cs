using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class RobotTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("bound_radius")]
        public BoundRadius BoundRadius;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
        }
    }
}
